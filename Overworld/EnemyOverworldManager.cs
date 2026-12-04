
using BepInEx.Logging;
using BPHBEnemyLoader.EnemyData;
using BPHBEnemyLoader.Utils;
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
        PlayerController playerController;
        public EnemyOverworldManager()
        {
            enemies = new List<Enemy>();
            playerController = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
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
                    SpawnEnemy(enemy);
                }
            }
        }

        private void SpawnEnemy(Enemy enemy)
        {
            GameObject enemyInstance = UnityEngine.Object.Instantiate(enemy.prefab.prefab, enemy.overworld.position, enemy.overworld.rotation);
            Animator animator = enemyInstance.GetComponent<Animator>();

            CapsuleCollider col = enemyInstance.AddComponent<CapsuleCollider>();
            InitCollider(col);

            MonsterState state = enemyInstance.AddComponent<MonsterState>();
            InitMonsterState(enemy, state);

            EngageMonsterBattle battle = enemyInstance.AddComponent<EngageMonsterBattle>();
            InitEngageMonsterBattle(enemy, battle);

            PatrolAi patrolAi = enemyInstance.AddComponent<PatrolAi>();
            InitPatrolAI();

            NavMeshAgent agent = enemyInstance.AddComponent<NavMeshAgent>();
            InitNavMeshAgent(agent);

            if (animator != null)
            {
                BPHBLogger.Log("animator");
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
            //todo if needed
        }

        private void InitEngageMonsterBattle(Enemy enemy, EngageMonsterBattle battle)
        {
            GameObject woods = Resources.Load<GameObject>("WoodsBG");
            typeof(EngageMonsterBattle).GetField("BattleGround", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(battle, woods);              //todo
            typeof(EngageMonsterBattle).GetField("MonsterPref", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(battle, enemy.prefab.prefab);
            typeof(EngageMonsterBattle).GetField("screenFadeTime", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(battle, 2.5f);
            typeof(EngageMonsterBattle).GetField("battleEnganged", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(battle, false); //todo this will beak if the name if corrected in futur
            typeof(EngageMonsterBattle).GetField("loadAnotherSceneAfterBattle", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(battle, false);
        }

        private void InitPatrolAI()
        {

        }

        private void InitCollider(CapsuleCollider col)
        {
            col.radius = 0.5f;
            col.height = 2f;
            col.isTrigger = true;
        }
    }
}
