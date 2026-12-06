using BPHBEnemyLoader.EnemyData;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace BPHBEnemyLoader.Battle
{
    internal class BPHBBattleController : EnemyBattleControllerAbstract
    {
        public EnemyBattleState monsterState;

        private bool faceLickAttack;

        private bool victoryResolved;

        private Coroutine activeAction;

        private Enemy enemy;

        private string lastAnimName;

        public void Initialize(Enemy enemy)
        {
            this.enemy = enemy;
            base.luciBattleAnimator = enemy.battle.luciAnimator;
        }

        protected override void Start()
        {
            base.Start();
            base.aphrodesiacSemen = true;
            this.monsterState = EnemyBattleState.IDLE;
        }
        

        public override void ChoseAction()
        {
            if (this.victoryResolved)
            {
                return;
            }
            if (this.battleSystem.enemyTurnSkip)
            {
                this.activeAction = base.StartCoroutine(base._TurnSkip());
                return;
            }
            if (this.pushedAway)
            {
                this.monsterState = EnemyBattleState.IDLE;
            }
            EnemyBattleAttack attack = FindNextAttack();
            base.StartCoroutine(ExecuteAttack(attack));
            
        }

        private IEnumerator ExecuteAttack(EnemyBattleAttack attack)
        {
            if (this.victoryResolved)
            {
                yield break;
            }

            this.pushedAway = false;
            this.animator.SetBool(enemy.battle.gotHitAnimName, false);

            if (EnemyBattleState.IDLE == attack.target)
            {
                this.animator.SetBool(attack.animName, true);
                lastAnimName = attack.animName;
                this.animator.speed = attack.animSpeed;
                LuciBattleController.instance.animator.speed = this.animator.speed;

                BattleExpressions.instance.SetExpression(BattleExpressions.ExpressionState.Normal);
                base.FinishActionLog();
                this.creatureCumming = false;
                this.battleSystem.state = BattleState.PLAYERTURN;
                this.battleSystem.PlayerTurn();
                yield break;
            }

            this.battleSystem.StartCoroutine(this.battleSystem.ShowSkill(attack.name));
            this.actionLog.Begin(this.battleSystem.enemyUnit, attack.name, ".");
            yield return new WaitForSeconds(1f);
            base.StartCoroutine(this.battleSystem.FadeBattleMusicCoroutine());
            yield return new WaitForSeconds(1f);
            this.animator.SetBool(attack.animName, true);
            lastAnimName = attack.animName;
            this.animator.speed = attack.animSpeed;
            LuciBattleController.instance.animator.speed = this.animator.speed;
            LuciBattleController.instance.playerState = attack.grab ? LuciBattleController.PlayerState.TEASED : LuciBattleController.instance.playerState;
            yield return new WaitForSeconds(5f);
            BattleExpressions.instance.SetExpression(BattleExpressions.ExpressionState.Enduring);
            BattleCamSwitcher.Instance.ToogleGrabCam1();
            this.battleSystem.dialogueText.text = this.battleSystem.enemyUnit.unitName + " " + attack.battleLogActionText;
            base.FinishActionLog();
            this.monsterState = attack.target;
            yield return new WaitForSeconds(attack.duration);
            if(this.creatureCumming)
            {
                BattleCamSwitcher.Instance.ToogleTeaseCam2();
                this.pumpCount = this.battleSystem.enemyUnit.totalPumpsCount;
                this.animator.speed = 0.4f;
                LuciBattleController.instance.animator.speed = this.animator.speed;
                LuciBattleController.instance.animator.SetBool(attack.cumAnimName, true); //todo***********************************************************************************
                this.animator.SetBool(attack.cumAnimName, true);
                //this.slideInSound.Play();
                this.screenEffect.CumEffect();
                yield return new WaitForSeconds(attack.cumDuration);
                this.animator.speed = 0.5f;
                LuciBattleController.instance.animator.speed = this.animator.speed;
                //this.slideInSound.Play();
                LuciBattleController.instance.animator.SetBool("cummingTwo", false); //todo***********************************************************************************
                this.animator.SetBool(attack.cumAnimName, false);
                this.screenEffect.StopCumEffect();
                yield return new WaitForSeconds(2f);
                this.animator.speed = 1f;
                LuciBattleController.instance.animator.speed = this.animator.speed;
                this.battleSystem.enemyUnit.currentLust = 0;
                this.battleSystem.enemyUnit.currentOrg = 0f;
                this.battleSystem.enemyHUD.SetLust(0, this.battleSystem.enemyUnit.maxLust);
                this.battleSystem.enemyHUD.SetOrg(0f, this.battleSystem.enemyUnit.maxOrg);
                this.pumpCount = this.battleSystem.enemyUnit.totalPumpsCount;
                this.cumEvent = false;
                this.onSexAttack = false;
                this.creatureCumming = false;
                if (!this.screenEffect.playerStats.pregnant && !this.screenEffect.playerStats.wombProtIsActive)
                {
                    base.ApplyCreatureSemenType();
                    this.screenEffect.PregnancyRoll();
                }
                if (this.ResolveRoutineOutcome())
                {
                    yield break;
                }
                //BattleCamSwitcher.Instance.ToogleFemPovCam();//todo***********************************************************************************
                base.FinishActionLog();
                this.creatureCumming = false;
                this.battleSystem.state = BattleState.PLAYERTURN;
                this.battleSystem.PlayerTurn();
                yield break;
            }
            else
            {
                if (attack.lustDamagePerThrust > 0)
                {
                    base._DealSpecificLustDamage(attack.lustDamagePerThrust);
                }
                this.animator.speed = 0.5f;
                LuciBattleController.instance.animator.speed = this.animator.speed;
                BattleCamSwitcher.Instance.ToogleSexIdleCam2();
                if (this.ResolveRoutineOutcome())
                {
                    yield break;
                }
                base.FinishActionLog();
                this.battleSystem.state = BattleState.PLAYERTURN;
                yield return base._WaitAMomentThenPlayerTurn();
                yield break;
            }
        }


        private bool ResolveRoutineOutcome()
        {
            if (this.victoryResolved)
            {
                return true;
            }
            LuciBattleController instance = LuciBattleController.instance;
            if (this.battleSystem.enemyUnit.currentHp <= 0)
            {
                this.sexDeath = true;
                this.creatureCumming = false;
                this.cumEvent = false;
                this.onSexAttack = false;
                instance.gaveIn = false;
                instance.submitting = false;
                this.screenEffect.StopCumEffect();
                this.animator.SetBool(lastAnimName, false);
                this.battleSystem.state = BattleState.WON;
                this.battleSystem.EndBattle();
                return true;
            }
            if (this.battleSystem.playerUnit.currentMalus >= this.battleSystem.playerUnit.maxHp && !instance.submitting)
            {
                instance.gaveIn = true;
                this.battleSystem.state = BattleState.PLAYERTURN;
                this.battleSystem.PlayerTurn();
                return true;
            }
            return false;
        }

        private EnemyBattleAttack FindNextAttack()
        {
            float roll = UnityEngine.Random.Range(0f, (float)enemy.battle.attackSequences.sequences[monsterState].Sum(x => x.probability));

            foreach (EnemyBattleAttack attack in enemy.battle.attackSequences.sequences[monsterState])
            {
                if(LuciBattleController.instance.confusedTurn || LuciBattleController.instance.submitting)
                {
                    if (attack.isPriorityAttackWhenPlayerVulnerable)
                    {
                        return attack;
                    }
                }
                else
                {
                    roll -= attack.probability;
                    if(roll < 0f)
                    {
                        return attack;
                    }
                }
            }
            throw new Exception("Cannot find next attack");
        }






















    }
}
