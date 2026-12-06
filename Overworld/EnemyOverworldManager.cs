
using BepInEx.Logging;
using BPHBEnemyLoader.Battle;
using BPHBEnemyLoader.EnemyData;
using BPHBEnemyLoader.Utils;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace BPHBEnemyLoader.Overworld
{
    internal class EnemyOverworldManager
    {
        List<Enemy> enemies;
        public EnemyOverworldManager()
        {
            enemies = new List<Enemy>();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        public void AddEnemy(Enemy enemy)
        { 
            enemies.Add(enemy);
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            BPHBLogger.Log("Loaded scene: " + scene.name); //todo remove

            foreach (Enemy enemy in enemies)
            {
                if (scene.name == enemy.overworld.sceneName)
                {
                    BPHBLogger.Log("Found scene");

                    try
                    {
                        SpawnEnemy(enemy);
                    }catch(Exception e)
                    {
                        BPHBLogger.Log(e.Message);
                        BPHBLogger.Log(e.StackTrace);
                    }
                }
            }
        }

        private void AddBattleScripts(Enemy enemy, GameObject prefab)
        {
            Unit unit = prefab.AddComponent<Unit>();

            unit.unitName = "Test enemy";
            unit.currentMalus = 0;
            unit.currentMana = 0;
            unit.maxMana = 0;
            unit.maxLust = 100;
            unit.currentLust = 0;
            unit.currentOrg = 0;
            unit.goldDropMin = 10;
            unit.goldDropMax = 20;
            unit.GameOver = true;
            unit.semenPumpList = null; //? todo
            unit.fewerPumps = 3;//todo
            unit.additionalPumps = 10;//todo
            unit.chamber1 = true;
            unit.cumLustDamage = 5;
            unit.lustDamage = 5;
            unit.knockDownChance = 4;
            unit.resilience = 8;
            unit.sensitivity = 4;
            unit.vitality = 5;
            unit.sexuality = 4;
            unit.strength = 5;
            unit.dmgTxtPref = null;//todo
            unit.lustDmgTxt = null; //todo

            BPHBBattleController battleController = prefab.AddComponent<BPHBBattleController>();

            battleController.Initialize(enemy);
        }

        private void SpawnEnemy(Enemy enemy)
        {
            GameObject enemyInstance = UnityEngine.Object.Instantiate(enemy.prefab.prefab, enemy.overworld.position, enemy.overworld.rotation);
            Animator animator = enemyInstance.GetComponent<Animator>();

            CapsuleCollider col = enemyInstance.AddComponent<CapsuleCollider>();
            InitCollider(col);

            EngageMonsterBattle battle = enemyInstance.AddComponent<EngageMonsterBattle>();
            InitEngageMonsterBattle(enemy, battle);

            NavMeshAgent agent = enemyInstance.AddComponent<NavMeshAgent>();
            InitNavMeshAgent(agent);

            if(agent == null)
            {
                throw new Exception("NAVMESHAGENT NULL");
            }

            PatrolAi patrolAi = enemyInstance.AddComponent<PatrolAi>();
            InitPatrolAI(enemy, patrolAi, animator);

            MonsterState state = enemyInstance.AddComponent<MonsterState>();
            InitMonsterState(enemy, state);

            if (animator != null)
            {
                BPHBLogger.Log("animator");

                if (patrolAi.patrolPoints.Length < 2)
                {
                    throw new Exception("PATROL ERRORRRR");
                }
                if (agent == null)
                {
                    throw new Exception("NAVMESHAGENT NULL");
                }


                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    BPHBLogger.Log($"Animation: {clip.name}");
                }


                if (animator.runtimeAnimatorController != null)
                {

                }
                animator.Play(enemy.overworld.idleAnimName);
            }
        }

        private void InitNavMeshAgent(NavMeshAgent agent)
        {
            agent.speed = 2f;
            agent.angularSpeed = 200f;
            agent.acceleration = 8f;
            agent.stoppingDistance = 0f;
            agent.radius = 0.1f;
            agent.height = 2f;
            agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            agent.avoidancePriority = 50;
            agent.autoTraverseOffMeshLink = true;
            agent.autoRepath = true;
            agent.areaMask = NavMesh.AllAreas;
        }

        private void InitMonsterState(Enemy enemy, MonsterState monster)
        {
            MethodInfo method = typeof(MonsterState).GetMethod("GenerateGuid",BindingFlags.Instance | BindingFlags.NonPublic);
            method.Invoke(monster, null);
        }

        private void InitEngageMonsterBattle(Enemy enemy, EngageMonsterBattle battle)
        {
            GameObject woods = Resources.Load<GameObject>("WoodsBG");
            typeof(EngageMonsterBattle).GetField("BattleGround", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(battle, woods);              //todo
            battle.MonsterPref = enemy.prefab.prefab;
            AddBattleScripts(enemy, battle.MonsterPref);
            battle.screenFadeTime = 2.5f;
            battle.battleEnganged = false;
            battle.loadAnotherSceneAfterBattle = false;
        }

        private void InitPatrolAI(Enemy enemy, PatrolAi patrol, Animator animator)
        {
            patrol.isRunningCreature = false;
            patrol.patrolPoints = GetTransformsFromVector3(enemy);
            patrol.stayDuration = 8;
            patrol.fieldOfView = 170;
            patrol.detectionRange = 10;
            patrol.closeRange = 5;
            patrol.player = UnityEngine.Object.FindAnyObjectByType<PlayerController>().transform;
            patrol.attackRange = 3;
            patrol.facePlayerDuration = 1.5f;
            patrol.rotationSpeed = 90;
            patrol.chaseDuration = 15;
            patrol.minDistanceToGiveUpChase = 4;
            patrol.maxChaseDistance = 15;
            patrol.lockFacingOnAttack = false;
            patrol.lockFacingOnPunchLeap = false;
            patrol.trackPlayerDuringAttack = false;
            patrol.attackTrackingRotationSpeed = 720;
            patrol.lungeDuringAttack = true;
            patrol.attackTrackingRotationSpeed = 8;
            patrol.attackLungeDuration = 0.35f;
            patrol.attackLungeStopDistance = 0.2f;
            patrol.animator = animator;
            patrol.attackStateName = enemy.overworld.attackAnimName;
            patrol.postAttackDelay = 0.15f;
            patrol.leapOnPunchEvent = true; //todo
            patrol.punchLeapDistance = 5;
            patrol.punchLeapDuration = 0.5f;
            patrol.punchLeapTowardsPlayer = true;
            patrol.warpAgentAfterPunchLeap = false;
            patrol.patrolSpeed = 3.5f;
            patrol.chaseSpeed = 3.5f;
            patrol.chaseCooldown = 5;
            patrol.isChasing = false;
            patrol.ignorePregnancy = false;
            patrol.LuciPregnant = false;

            patrol.footSteps = new AudioSource[0];

            //  patrol.footSteps[0].clip = enemy.overworld.footsteps[0];
            //  patrol.footSteps[1].clip = enemy.overworld.footsteps[1];
            //  patrol.footSteps[2].clip = enemy.overworld.footsteps[2];
            // patrol.footSteps[3].clip = enemy.overworld.footsteps[3];



            // patrol.punchSound = enemy.overworld.punchSound;
            // patrol.awareSound = enemy.overworld.awareSound;
            patrol.constantIdleSound = null;
            try
            {
               // patrol.InitializeStart();
            }catch(Exception e)
            {
                BPHBLogger.Log(e.Message);
            }
        }

        private void InitCollider(CapsuleCollider col)
        {
            col.radius = 2f;
            col.height = 2f;
            col.isTrigger = true;
        }

        private Transform[] GetTransformsFromVector3(Enemy enemy)
        {
            Transform[] transforms = new Transform[enemy.overworld.patrolPositions.Count];

            for(int i = 0; i < enemy.overworld.patrolPositions.Count; i++)
            {
                Vector3 direction;
                if (0 == i)
                {
                    direction = enemy.overworld.patrolPositions[i] - enemy.overworld.patrolPositions[enemy.overworld.patrolPositions.Count - 1];
                }
                else if(enemy.overworld.patrolPositions.Count - 1 == i)
                {
                    direction = enemy.overworld.patrolPositions[i] - enemy.overworld.patrolPositions[0];
                }
                else
                {
                    direction = enemy.overworld.patrolPositions[i] - enemy.overworld.patrolPositions[i - 1];
                }
                direction.y = 0;
                Quaternion rotation = Quaternion.LookRotation(direction);

                transforms[i] = new GameObject("patrolPoint " + i).transform;
                transforms[i].position = enemy.overworld.patrolPositions[i];
                transforms[i].rotation = rotation;
            }
            return transforms;
        }
    }
}
