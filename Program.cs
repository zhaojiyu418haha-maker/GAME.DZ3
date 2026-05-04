using System;

namespace ConsoleDuel
{
    // ==================== 玩家攻击策略接口 ====================
    public interface IPlayerAttackStrategy
    {
        int GetPlayerDamage(int roundIndex, int playerHp, int enemyHp);
    }

    // 轻击策略：固定 10 伤害
    public class LightPlayerAttackStrategy : IPlayerAttackStrategy
    {
        private const int Damage = 10;
        public int GetPlayerDamage(int roundIndex, int playerHp, int enemyHp) => Damage;
    }

    // 重击策略：12 + 力量 * 2，力量固定为 5
    public class HeavyPlayerAttackStrategy : IPlayerAttackStrategy
    {
        private readonly int _baseDamage;
        private readonly int _strength;
        private readonly int _step;

        public HeavyPlayerAttackStrategy(int baseDamage, int strength, int step)
        {
            _baseDamage = baseDamage;
            _strength = strength;
            _step = step;
        }

        public int GetPlayerDamage(int roundIndex, int playerHp, int enemyHp)
            => _baseDamage + _strength * _step;
    }

    // ==================== 敌人攻击策略接口 ====================
    public interface IEnemyAttackStrategy
    {
        int GetEnemyDamage(int roundIndex, int enemyHp, int playerHp);
    }

    // 激进策略：固定 15
    public class AggressiveEnemyStrategy : IEnemyAttackStrategy
    {
        private const int Damage = 15;
        public int GetEnemyDamage(int roundIndex, int enemyHp, int playerHp) => Damage;
    }

    // 谨慎策略：固定 8
    public class CarefulEnemyStrategy : IEnemyAttackStrategy
    {
        private const int Damage = 8;
        public int GetEnemyDamage(int roundIndex, int enemyHp, int playerHp) => Damage;
    }

    // 随机策略：从 {10,12,14} 中等概率选，种子固定 12345
    public class RandomEnemyStrategy : IEnemyAttackStrategy
    {
        private readonly Random _random = new Random(12345);
        private readonly int[] _damages = { 10, 12, 14 };

        public int GetEnemyDamage(int roundIndex, int enemyHp, int playerHp)
        {
            int index = _random.Next(0, 3); // 0,1,2
            return _damages[index];
        }
    }

    // ==================== 主程序 ====================
    class Program
    {
        static void Main(string[] args)
        {
            // 游戏常量
            const int maxPlayerHp = 100;
            const int startPlayerHp = 100;
            const int startEnemyHp = 100;
            const int playerStrength = 5;
            const int healAmount = 5;

            // 玩家攻击策略（两个独立对象）
            IPlayerAttackStrategy lightStrategy = new LightPlayerAttackStrategy();
            IPlayerAttackStrategy heavyStrategy = new HeavyPlayerAttackStrategy(12, playerStrength, 2);

            // 敌人策略（初始 Aggressive）
            IEnemyAttackStrategy currentEnemyStrategy = new AggressiveEnemyStrategy();
            string currentStrategyName = "Aggressive";
            bool switchedToCareful = false;
            bool switchedToRandom = false;

            // 游戏状态
            int playerHp = startPlayerHp;
            int enemyHp = startEnemyHp;
            int round = 1;

            // 主循环
            while (true)
            {
                // 显示状态和菜单
                Console.WriteLine($"--- Раунд {round} | Игрок {playerHp} HP | Сила {playerStrength} | Противник {enemyHp} HP | Стратегия: {currentStrategyName} ---");
                Console.WriteLine("1 - Лёгкий удар");
                Console.WriteLine("2 - Тяжёлый удар");
                Console.WriteLine("3 - Отдых");
                Console.WriteLine("4 - Показать состояние");
                Console.WriteLine("0 - Выход");
                Console.Write("Ваш выбор: ");

                string input = Console.ReadLine();
                int choice;
                bool isValidInput = int.TryParse(input, out choice);

                // 处理无效输入
                if (!isValidInput || choice < 0 || choice > 4)
                {
                    Console.WriteLine("Неверный ввод");
                    continue; // 不消耗回合，直接重新显示
                }

                // 退出游戏
                if (choice == 0)
                {
                    break;
                }

                // 显示状态（不消耗回合，不推进战斗）
                if (choice == 4)
                {
                    Console.WriteLine($"Игрок: {playerHp} HP | Противник: {enemyHp} HP | Сила: {playerStrength} | Раунд: {round} | Стратегия: {currentStrategyName}");
                    continue;
                }

                // ========== 玩家行动 ==========
                int playerDamage = 0;
                bool isHealing = false;

                switch (choice)
                {
                    case 1: // 轻击
                        playerDamage = lightStrategy.GetPlayerDamage(round, playerHp, enemyHp);
                        Console.WriteLine($"Игрок наносит лёгкий удар.");
                        break;
                    case 2: // 重击
                        playerDamage = heavyStrategy.GetPlayerDamage(round, playerHp, enemyHp);
                        Console.WriteLine($"Игрок наносит тяжёлый удар (база 12 + Сила×2 = {playerDamage}).");
                        break;
                    case 3: // 休息
                        playerHp += healAmount;
                        if (playerHp > maxPlayerHp) playerHp = maxPlayerHp;
                        Console.WriteLine($"Игрок отдыхает и восстанавливает {healAmount} HP.");
                        isHealing = true;
                        break;
                }

                // 扣除玩家造成的伤害（如果是攻击）
                if (!isHealing)
                {
                    enemyHp -= playerDamage;
                    if (enemyHp < 0) enemyHp = 0;
                }

                // 检查敌人是否死亡
                if (enemyHp <= 0)
                {
                    Console.WriteLine("Победа игрока!");
                    break;
                }

                // ========== 切换敌人策略（玩家行动后，敌人反击前） ==========
                // 规则：第一次 EnemyHp < 50 → Careful；第一次 EnemyHp < 25 → Random
                // 注意：先检查 < 25，再检查 < 50，且每个条件只触发一次
                if (!switchedToRandom && enemyHp < 25)
                {
                    currentEnemyStrategy = new RandomEnemyStrategy();
                    currentStrategyName = "Random";
                    switchedToRandom = true;
                    switchedToCareful = true; // 避免重复切到 Careful
                }
                else if (!switchedToCareful && enemyHp < 50)
                {
                    currentEnemyStrategy = new CarefulEnemyStrategy();
                    currentStrategyName = "Careful";
                    switchedToCareful = true;
                }

                // ========== 敌人反击 ==========
                int enemyDamage = currentEnemyStrategy.GetEnemyDamage(round, enemyHp, playerHp);
                playerHp -= enemyDamage;
                if (playerHp < 0) playerHp = 0;
                Console.WriteLine($"Противник наносит {enemyDamage} урона.");

                // 检查玩家是否死亡
                if (playerHp <= 0)
                {
                    Console.WriteLine("Победа противника!");
                    break;
                }

                // 回合数增加
                round++;
            }

            Console.WriteLine("Игра окончена. Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}