using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace TerminalRPG
{
    // Enum ve Sınıf Tanımlamaları
    public enum PlayerClass { Warrior, Archer, Mage, Rogue }
    public enum ItemType { Potion, Weapon, Armor, Quest }
    
    public class Item
    {
        public string Name { get; set; }
        public ItemType Type { get; set; }
        public int Quantity { get; set; }
        public string Description { get; set; }
        
        public Item(string name, ItemType type, int quantity, string description)
        {
            Name = name; Type = type; Quantity = quantity; Description = description;
        }
    }
    
    public class Player
    {
        public string Name { get; set; }
        public PlayerClass Class { get; set; }
        public int Level { get; set; }
        public int Experience { get; set; }
        public int ExperienceToNextLevel { get; set; }
        public int TotalExperience { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public int Energy { get; set; }
        public int MaxEnergy { get; set; }
        public int AttackPower { get; set; }
        public int Defense { get; set; }
        public int Gold { get; set; }
        public int TotalGoldEarned { get; set; }
        public int EnemiesDefeated { get; set; }
        public int CriticalChance { get; set; }
        public bool IsDefending { get; set; }
        public DateTime StartTime { get; set; }
        public TimeSpan PlayTime => DateTime.Now - StartTime;
        
        public Player(string name, PlayerClass playerClass)
        {
            Name = name; Class = playerClass; Level = 1; Experience = 0;
            ExperienceToNextLevel = 100; TotalExperience = 0; Gold = 50;
            TotalGoldEarned = 50; EnemiesDefeated = 0; StartTime = DateTime.Now;
            
            switch (playerClass)
            {
                case PlayerClass.Warrior: 
                    MaxHealth = 150; Health = MaxHealth; MaxEnergy = 50; 
                    Energy = MaxEnergy; AttackPower = 20; Defense = 15; CriticalChance = 10; 
                    break;
                case PlayerClass.Archer: 
                    MaxHealth = 100; Health = MaxHealth; MaxEnergy = 80; 
                    Energy = MaxEnergy; AttackPower = 15; Defense = 8; CriticalChance = 30; 
                    break;
                case PlayerClass.Mage: 
                    MaxHealth = 80; Health = MaxHealth; MaxEnergy = 120; 
                    Energy = MaxEnergy; AttackPower = 25; Defense = 5; CriticalChance = 15; 
                    break;
                case PlayerClass.Rogue: 
                    MaxHealth = 90; Health = MaxHealth; MaxEnergy = 70; 
                    Energy = MaxEnergy; AttackPower = 18; Defense = 10; CriticalChance = 25; 
                    break;
            }
        }
        
        public void TakeDamage(int damage)
        {
            if (IsDefending) damage = damage / 2;
            Health -= damage;
            if (Health < 0) Health = 0;
        }
        
        public void GainExperience(int amount) 
        { 
            Experience += amount; 
            TotalExperience += amount; 
            EnemiesDefeated++; 
        }
        
        public void LevelUp()
        {
            Level++; 
            Experience -= ExperienceToNextLevel; 
            ExperienceToNextLevel = (int)(ExperienceToNextLevel * 1.5);
            MaxHealth += MaxHealth / 10; 
            Health = MaxHealth; 
            MaxEnergy += 10; 
            Energy = MaxEnergy;
            AttackPower += AttackPower / 5; 
            Defense += 2; 
            CriticalChance += 1;
        }
        
        public void RegenerateEnergy() 
        { 
            Energy = Math.Min(MaxEnergy, Energy + 10); 
        }
    }
    
    public class Enemy
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public int AttackPower { get; set; }
        public int Defense { get; set; }
        public int ExperienceReward { get; set; }
        public int GoldReward { get; set; }
        
        public Enemy(string name, int health, int attackPower)
        {
            Name = name; 
            MaxHealth = health; 
            Health = health; 
            AttackPower = attackPower;
            Defense = attackPower / 3; 
            ExperienceReward = health / 5 + attackPower * 2;
            GoldReward = health / 10 + attackPower;
        }
        
        public void TakeDamage(int damage) 
        { 
            Health -= damage; 
            if (Health < 0) Health = 0; 
        }
        
        public bool IsAlive => Health > 0;
    }
    
    public class GameEngine
    {
        private Player player;
        private List<Enemy> enemies;
        private List<Item> inventory;
        private Random random;
        private int currentLevel;
        private bool isGameRunning;
        
        public GameEngine()
        {
            random = new Random(); 
            enemies = new List<Enemy>(); 
            inventory = new List<Item>();
            currentLevel = 1; 
            isGameRunning = true;
        }
        
        public void StartGame() 
        { 
            ShowIntro(); 
            CreatePlayer(); 
            MainGameLoop(); 
        }
        
        private void ShowIntro()
        {
            Console.Clear(); 
            PrintWithColor("====================================================", ConsoleColor.Yellow);
            PrintWithColor("           TERMINAL RPG - EPIK MACERA              ", ConsoleColor.Magenta);
            PrintWithColor("====================================================", ConsoleColor.Yellow);
            Console.WriteLine(); 
            PrintWithColor("HIKAYE:", ConsoleColor.Green);
            Console.WriteLine("Karanlik Lord 'Morgoth', dunyayi ele gecirdi."); 
            Console.WriteLine("Son umut olarak secilen kahraman, köyleri kurtarmali");
            Console.WriteLine("ve nihai savasta Morgoth'u yenmelidir."); 
            Console.WriteLine(); 
            PrintWithColor("KONTROLLER:", ConsoleColor.Blue);
            Console.WriteLine("1-4: Savas hamleleri"); 
            Console.WriteLine("I  : Envanteri görüntüle"); 
            Console.WriteLine("S  : Istatistikleri gör");
            Console.WriteLine("M  : Haritayi göster"); 
            Console.WriteLine("Q  : Oyunu kaydet ve çik"); 
            Console.WriteLine();
            PrintWithColor("UYARI: Bu bir terminal oyunudur. Renkler önemlidir!", ConsoleColor.Red);
            Console.WriteLine(); 
            Console.Write("Devam etmek için bir tusa basin..."); 
            Console.ReadKey();
        }
        
        private void CreatePlayer()
        {
            Console.Clear(); 
            PrintWithColor("KARAKTER OLUSTURMA", ConsoleColor.Cyan); 
            Console.WriteLine();
            Console.Write("Kahramanin adi: "); 
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) name = "Kahraman";
            PrintWithColor("\nSinif sec:", ConsoleColor.Yellow);
            Console.WriteLine("1. Savasci (Guclu, dayanikli)"); 
            Console.WriteLine("2. Okcu (Hizli, kritik vurus)");
            Console.WriteLine("3. Büyücü (Zeki, büyü gücü)"); 
            Console.WriteLine("4. Hirsiz (Cevik, sürpriz saldiri)");
            PlayerClass playerClass = PlayerClass.Warrior;
            while (true)
            {
                Console.Write("\nSecimin (1-4): "); 
                string choice = Console.ReadLine();
                switch (choice) 
                { 
                    case "1": playerClass = PlayerClass.Warrior; break; 
                    case "2": playerClass = PlayerClass.Archer; break;
                    case "3": playerClass = PlayerClass.Mage; break; 
                    case "4": playerClass = PlayerClass.Rogue; break; 
                    default: continue; 
                }
                break;
            }
            player = new Player(name, playerClass); 
            inventory.Add(new Item("Kücük Iksir", ItemType.Potion, 3, "Cani 30 yeniler"));
            inventory.Add(new Item("Basit Kiliç", ItemType.Weapon, 1, "5-10 hasar")); 
            PrintWithColor($"\n{player.Name} adli {player.Class} olusturuldu!", ConsoleColor.Green);
            Thread.Sleep(1500);
        }
        
        private void MainGameLoop()
        {
            while (isGameRunning)
            {
                Console.Clear(); 
                ShowLocation(); 
                ShowPlayerStatus();
                if (enemies.Count == 0) GenerateEnemies(); 
                ShowCombatOptions();
                string input = Console.ReadLine()?.ToUpper();
                switch (input) 
                { 
                    case "1": Attack(); break; 
                    case "2": UseSkill(); break; 
                    case "3": UseItem(); break;
                    case "4": Defend(); break; 
                    case "I": ShowInventory(); break; 
                    case "S": ShowStatistics(); break;
                    case "M": ShowMap(); break; 
                    case "Q": SaveAndQuit(); break; 
                    default: PrintWithColor("Gecersiz secim!", ConsoleColor.Red); Thread.Sleep(1000); break; 
                }
                if (enemies.Count > 0 && player.Health > 0) EnemyTurn();
                if (enemies.Count == 0 && player.Health > 0) LevelComplete();
                if (player.Health <= 0) { GameOver(); break; }
            }
        }
        
        private void ShowLocation()
        {
            string[] locations = { 
                "Karanlik Orman", 
                "Dag Gecidi", 
                "Terk Edilmis Magara", 
                "Volkanik Bolge", 
                "Lanetli Mezarlik", 
                "Morgoth Kalesi" 
            };
            int locationIndex = Math.Min(currentLevel - 1, locations.Length - 1);
            PrintWithColor($"KONUM: {locations[locationIndex]} - Seviye {currentLevel}", ConsoleColor.Magenta);
            PrintWithColor($"GUN: {currentLevel * 3}", ConsoleColor.DarkCyan); 
            Console.WriteLine();
        }
        
        private void ShowPlayerStatus()
        {
            Console.ForegroundColor = ConsoleColor.Green; 
            Console.Write($"CAN: {player.Health}/{player.MaxHealth}");
            Console.ForegroundColor = ConsoleColor.Blue; 
            Console.Write($" | ENERJI: {player.Energy}/{player.MaxEnergy}");
            Console.ForegroundColor = ConsoleColor.Yellow; 
            Console.Write($" | SEVIYE: {player.Level}");
            Console.ForegroundColor = ConsoleColor.White; 
            Console.Write($" | ALTIN: {player.Gold}");
            Console.ForegroundColor = ConsoleColor.Red; 
            Console.Write($" | GUC: {player.AttackPower}");
            Console.ForegroundColor = ConsoleColor.Cyan; 
            Console.WriteLine($" | SAVUNMA: {player.Defense}"); 
            Console.ResetColor();
            
            int xpBarLength = 20; 
            int filledLength = (int)((double)player.Experience / player.ExperienceToNextLevel * xpBarLength);
            string xpBar = new string('#', filledLength) + new string('.', xpBarLength - filledLength);
            Console.ForegroundColor = ConsoleColor.DarkYellow; 
            Console.Write($"XP: [{xpBar}] ");
            Console.WriteLine($"{player.Experience}/{player.ExperienceToNextLevel}"); 
            Console.ResetColor();
        }
        
        private void ShowCombatOptions()
        {
            Console.WriteLine("\nHAMLE SECENEKLERI:"); 
            Console.WriteLine("==========================================");
            if (enemies.Count > 0) 
            { 
                Console.WriteLine($"DUSMANLAR ({enemies.Count}):");
                for (int i = 0; i < enemies.Count; i++) 
                { 
                    var enemy = enemies[i]; 
                    string healthBar = GetHealthBar(enemy.Health, enemy.MaxHealth, 10);
                    Console.ForegroundColor = ConsoleColor.Red; 
                    Console.Write($"{i + 1}. {enemy.Name} "); 
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"[{healthBar}] {enemy.Health}/{enemy.MaxHealth} HP"); 
                    Console.ResetColor(); 
                } 
            }
            Console.WriteLine("\n1. Saldir (Enerji: 5)"); 
            Console.WriteLine("2. Ozel Yetenek"); 
            Console.WriteLine("3. Esya Kullan");
            Console.WriteLine("4. Savun (Savunma +50%)"); 
            Console.WriteLine("-------------------"); 
            Console.WriteLine("I. Envanter");
            Console.WriteLine("S. Istatistikler"); 
            Console.WriteLine("M. Harita"); 
            Console.WriteLine("Q. Kaydet ve Çik");
            Console.WriteLine("=========================================="); 
            Console.Write("Secimin: ");
        }
        
        private void GenerateEnemies()
        {
            enemies.Clear(); 
            string[][] enemyGroups = { 
                new[] { "Kurt Surusu", "Ork Avcisi", "Kücük Goblin" }, 
                new[] { "Kara Ork", "Zombi Savasci", "Büyücü Iskelet" },
                new[] { "Dev Orumcek", "Trol", "Gölge Avcisi" }, 
                new[] { "Ates Elementali", "Tas Dev", "Ejder Yavrusu" },
                new[] { "Ölüm Sovalyesi", "Lich", "Karanlik Rahip" }, 
                new[] { "MORGOTH (BOSS)", "Karanlik Sovalye", "Yikim Büyücüsü" } 
            };
            int groupIndex = Math.Min(currentLevel - 1, enemyGroups.Length - 1); 
            int enemyCount = random.Next(1, 4);
            for (int i = 0; i < enemyCount; i++) 
            { 
                string enemyName = enemyGroups[groupIndex][i % enemyGroups[groupIndex].Length];
                int baseHealth = 30 + (currentLevel * 10); 
                int baseAttack = 5 + (currentLevel * 2);
                enemies.Add(new Enemy($"{enemyName}", baseHealth + random.Next(-5, 15), baseAttack + random.Next(-2, 5))); 
            }
            PrintWithColor($"{enemies.Count} dusman ortaya çikti!", ConsoleColor.Red); 
            Thread.Sleep(1500);
        }
        
        private void Attack()
        {
            if (player.Energy < 5) 
            { 
                PrintWithColor("Yeterli enerjin yok!", ConsoleColor.Red); 
                Thread.Sleep(1000); 
                return; 
            }
            player.Energy -= 5; 
            Console.WriteLine("\nHedef sec:"); 
            for (int i = 0; i < enemies.Count; i++) 
                Console.WriteLine($"{i + 1}. {enemies[i].Name} ({enemies[i].Health} HP)");
            
            if (int.TryParse(Console.ReadLine(), out int targetIndex) && targetIndex > 0 && targetIndex <= enemies.Count)
            { 
                var target = enemies[targetIndex - 1]; 
                int damage = CalculateDamage(player.AttackPower, target.Defense);
                bool isCritical = random.Next(100) < player.CriticalChance; 
                if (isCritical) 
                { 
                    damage = (int)(damage * 1.5);
                    PrintWithColor($"KRITIK VURUS! {damage} hasar!", ConsoleColor.Magenta); 
                } 
                else 
                    Console.WriteLine($"{target.Name}'a {damage} hasar verdin!");
                
                target.TakeDamage(damage); 
                if (target.Health <= 0) 
                { 
                    PrintWithColor($"{target.Name} yenildi!", ConsoleColor.Green);
                    player.GainExperience(target.ExperienceReward); 
                    player.Gold += target.GoldReward; 
                    enemies.Remove(target);
                    if (random.Next(100) < 30) 
                    { 
                        var loot = GenerateLoot(); 
                        inventory.Add(loot); 
                        PrintWithColor($"{loot.Name} buldun!", ConsoleColor.Yellow); 
                    } 
                } 
            }
            Thread.Sleep(1500);
        }
        
        private void UseSkill()
        {
            Console.Clear(); 
            PrintWithColor($"{player.Class} YETENEKLERI", ConsoleColor.Cyan); 
            Console.WriteLine($"Enerji: {player.Energy}/{player.MaxEnergy}"); 
            Console.WriteLine();
            
            Dictionary<PlayerClass, (string, int, string)> skills = new Dictionary<PlayerClass, (string, int, string)>
            { 
                { PlayerClass.Warrior, ("Kilic Firtinasi", 15, "Tum dusmanlara hasar ver") }, 
                { PlayerClass.Archer, ("Çoklu Atis", 10, "3 hedefe ok at") },
                { PlayerClass.Mage, ("Ates Topu", 20, "Yüksek hasarli büyü") }, 
                { PlayerClass.Rogue, ("Sürpriz Saldiri", 12, "3x kritik sansi") } 
            };
            
            var (skillName, energyCost, description) = skills[player.Class]; 
            Console.WriteLine($"1. {skillName}"); 
            Console.WriteLine($"   Enerji: {energyCost} | {description}");
            Console.WriteLine("\n2. Geri Don"); 
            Console.Write("\nSecimin: "); 
            string choice = Console.ReadLine();
            
            if (choice == "1" && player.Energy >= energyCost) 
            { 
                player.Energy -= energyCost; 
                switch (player.Class) 
                { 
                    case PlayerClass.Warrior: WarriorSkill(); break;
                    case PlayerClass.Archer: ArcherSkill(); break; 
                    case PlayerClass.Mage: MageSkill(); break; 
                    case PlayerClass.Rogue: RogueSkill(); break; 
                } 
            }
            else if (choice == "1") 
                PrintWithColor("Yeterli enerjin yok!", ConsoleColor.Red); 
            
            Thread.Sleep(2000);
        }
        
        private void WarriorSkill() 
        { 
            PrintWithColor("KILIC FIRTINASI!", ConsoleColor.Red); 
            int totalDamage = 0;
            foreach (var enemy in enemies.ToList()) 
            { 
                int damage = CalculateDamage(player.AttackPower / 2, enemy.Defense); 
                enemy.TakeDamage(damage); 
                totalDamage += damage;
                if (enemy.Health <= 0) 
                { 
                    PrintWithColor($"{enemy.Name} yenildi!", ConsoleColor.Green); 
                    player.GainExperience(enemy.ExperienceReward);
                    player.Gold += enemy.GoldReward; 
                    enemies.Remove(enemy); 
                } 
            } 
            Console.WriteLine($"Tum dusmanlara toplam {totalDamage} hasar!"); 
        }
        
        private void ArcherSkill() 
        { 
            PrintWithColor("ÇOKLU ATIS!", ConsoleColor.Green);
            for (int i = 0; i < Math.Min(3, enemies.Count); i++) 
            { 
                var enemy = enemies[i]; 
                int damage = CalculateDamage(player.AttackPower * 2 / 3, enemy.Defense);
                enemy.TakeDamage(damage); 
                Console.WriteLine($"{enemy.Name}'a {damage} hasar!"); 
                if (enemy.Health <= 0) 
                { 
                    PrintWithColor($"{enemy.Name} yenildi!", ConsoleColor.Green);
                    player.GainExperience(enemy.ExperienceReward); 
                    player.Gold += enemy.GoldReward; 
                    enemies.Remove(enemy); 
                } 
            } 
        }
        
        private void MageSkill() 
        { 
            PrintWithColor("ATES TOPU!", ConsoleColor.Magenta); 
            if (enemies.Count > 0) 
            { 
                var target = enemies[0];
                int damage = CalculateDamage(player.AttackPower * 2, target.Defense); 
                target.TakeDamage(damage); 
                Console.WriteLine($"{target.Name}'a {damage} hasar!");
                if (target.Health <= 0) 
                { 
                    PrintWithColor($"{target.Name} yenildi!", ConsoleColor.Green); 
                    player.GainExperience(target.ExperienceReward);
                    player.Gold += target.GoldReward; 
                    enemies.Remove(target); 
                } 
            } 
        }
        
        private void RogueSkill() 
        { 
            PrintWithColor("SÜRPRIZ SALDIRI!", ConsoleColor.DarkYellow); 
            if (enemies.Count > 0) 
            { 
                var target = enemies[0];
                player.CriticalChance *= 3; 
                int damage = CalculateDamage(player.AttackPower, target.Defense); 
                player.CriticalChance /= 3; 
                target.TakeDamage(damage);
                Console.WriteLine($"{target.Name}'a {damage} hasar!"); 
                if (target.Health <= 0) 
                { 
                    PrintWithColor($"{target.Name} yenildi!", ConsoleColor.Green);
                    player.GainExperience(target.ExperienceReward); 
                    player.Gold += target.GoldReward; 
                    enemies.Remove(target); 
                } 
            } 
        }
        
        private void UseItem()
        {
            Console.Clear(); 
            PrintWithColor("ENVANTER", ConsoleColor.Yellow); 
            Console.WriteLine();
            if (inventory.Count == 0) 
            { 
                PrintWithColor("Envanter bos!", ConsoleColor.Red); 
                Thread.Sleep(1000); 
                return; 
            }
            
            for (int i = 0; i < inventory.Count; i++) 
            { 
                var item = inventory[i]; 
                Console.ForegroundColor = GetItemColor(item.Type);
                Console.WriteLine($"{i + 1}. {item.Name} x{item.Quantity} - {item.Description}"); 
                Console.ResetColor(); 
            }
            
            Console.WriteLine($"\n{inventory.Count + 1}. Geri Don"); 
            Console.Write("\nKullanmak istedigin esya: ");
            
            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= inventory.Count)
            { 
                var item = inventory[choice - 1]; 
                switch (item.Type) 
                { 
                    case ItemType.Potion: 
                        int healAmount = 30;
                        player.Health = Math.Min(player.MaxHealth, player.Health + healAmount); 
                        PrintWithColor($"{item.Name} kullandin! +{healAmount} Can", ConsoleColor.Green); 
                        break;
                    case ItemType.Weapon: 
                        int attackBonus = 5; 
                        player.AttackPower += attackBonus; 
                        PrintWithColor($"{item.Name} kusandin! +{attackBonus} Saldiri", ConsoleColor.Cyan); 
                        break;
                    case ItemType.Armor: 
                        int defenseBonus = 3; 
                        player.Defense += defenseBonus; 
                        PrintWithColor($"{item.Name} giydin! +{defenseBonus} Savunma", ConsoleColor.Blue); 
                        break; 
                }
                item.Quantity--; 
                if (item.Quantity <= 0) 
                    inventory.RemoveAt(choice - 1); 
            } 
            Thread.Sleep(1500);
        }
        
        private void Defend() 
        { 
            player.IsDefending = true; 
            PrintWithColor("Savunma pozisyonu aldin! (Sonraki hasar %50 azalacak)", ConsoleColor.Blue); 
            Thread.Sleep(1500); 
        }
        
        private void ShowInventory()
        {
            Console.Clear(); 
            PrintWithColor("ENVANTER DETAY", ConsoleColor.Yellow); 
            Console.WriteLine($"Altin: {player.Gold}"); 
            Console.WriteLine();
            
            if (inventory.Count == 0) 
                PrintWithColor("Envanter bos!", ConsoleColor.DarkGray);
            else 
            { 
                var groupedItems = inventory.GroupBy(i => i.Name); 
                foreach (var group in groupedItems) 
                { 
                    var item = group.First();
                    Console.ForegroundColor = GetItemColor(item.Type); 
                    Console.Write($"{item.Name} x{group.Sum(i => i.Quantity)}"); 
                    Console.ResetColor();
                    Console.WriteLine($" - {item.Description}"); 
                } 
            } 
            
            Console.WriteLine("\n----------------------------------------"); 
            Console.WriteLine("Ekipman:");
            Console.WriteLine($"Saldiri: {player.AttackPower}"); 
            Console.WriteLine($"Savunma: {player.Defense}"); 
            Console.WriteLine($"Kritik Sans: {player.CriticalChance}%");
            Console.Write("\nDevam etmek için bir tusa basin..."); 
            Console.ReadKey();
        }
        
        private void ShowStatistics()
        {
            Console.Clear(); 
            PrintWithColor("ISTATISTIKLER", ConsoleColor.Cyan); 
            Console.WriteLine();
            Console.WriteLine($"Kahraman: {player.Name}"); 
            Console.WriteLine($"Sinif: {player.Class}"); 
            Console.WriteLine($"Seviye: {player.Level}");
            Console.WriteLine($"Toplam XP: {player.TotalExperience}"); 
            Console.WriteLine($"Yenilen Dusman: {player.EnemiesDefeated}");
            Console.WriteLine($"Toplam Altin: {player.TotalGoldEarned}"); 
            Console.WriteLine($"Tamamlanan Seviye: {currentLevel - 1}");
            Console.WriteLine($"Oyun Suresi: {player.PlayTime.TotalMinutes:F0} dakika"); 
            Console.WriteLine("\nSinif Bonuslari:");
            switch (player.Class) 
            { 
                case PlayerClass.Warrior: 
                    Console.WriteLine("+%20 Maksimum Can"); 
                    Console.WriteLine("+5 Temel Saldiri"); 
                    break;
                case PlayerClass.Archer: 
                    Console.WriteLine("+%30 Kritik Sans"); 
                    Console.WriteLine("+10 Temel Enerji"); 
                    break;
                case PlayerClass.Mage: 
                    Console.WriteLine("+%50 Büyü Hasari"); 
                    Console.WriteLine("+5 Enerji Rejenerasyonu"); 
                    break;
                case PlayerClass.Rogue: 
                    Console.WriteLine("+%40 Kritik Hasar"); 
                    Console.WriteLine("+10 Kacis Sansi"); 
                    break; 
            }
            Console.Write("\nDevam etmek için bir tusa basin..."); 
            Console.ReadKey();
        }
        
        private void ShowMap()
        {
            Console.Clear(); 
            PrintWithColor("DUNYA HARITASI", ConsoleColor.Magenta); 
            Console.WriteLine();
            
            string[] locations = { 
                "1. Karanlik Orman (Tamamlandi)", 
                "2. Dag Gecidi", 
                "3. Terk Edilmis Magara", 
                "4. Volkanik Bolge",
                "5. Lanetli Mezarlik", 
                "6. Morgoth Kalesi (SON)", 
                "7. Sonsuz Zindanlar (Endless)" 
            };
            
            for (int i = 0; i < locations.Length; i++) 
            { 
                if (i < currentLevel) 
                { 
                    Console.ForegroundColor = ConsoleColor.Green; 
                    Console.WriteLine($"{locations[i]} [X]"); 
                }
                else if (i == currentLevel) 
                { 
                    Console.ForegroundColor = ConsoleColor.Yellow; 
                    Console.WriteLine($"{locations[i]} <-- SU ANKI"); 
                }
                else 
                { 
                    Console.ForegroundColor = ConsoleColor.DarkGray; 
                    Console.WriteLine($"{locations[i]} [KILITLI]"); 
                } 
            } 
            
            Console.ResetColor();
            Console.WriteLine("\n========================================"); 
            Console.WriteLine("Harita Anahtari:"); 
            Console.WriteLine("[X] Tamamlandi");
            Console.WriteLine("<-- Su anki konum"); 
            Console.WriteLine("[KILITLI] Sonraki seviyeler"); 
            Console.Write("\nDevam etmek için bir tusa basin..."); 
            Console.ReadKey();
        }
        
        private void EnemyTurn()
        {
            PrintWithColor("\nDUSMAN SIRASI:", ConsoleColor.Red); 
            foreach (var enemy in enemies) 
            { 
                int damage = CalculateDamage(enemy.AttackPower, player.IsDefending ? player.Defense * 2 : player.Defense);
                if (player.Class == PlayerClass.Rogue && random.Next(100) < 10) 
                { 
                    PrintWithColor($"{enemy.Name} saldirdi ama kactin!", ConsoleColor.Green); 
                    continue; 
                }
                player.TakeDamage(damage); 
                Console.WriteLine($"{enemy.Name} sana {damage} hasar verdi!"); 
                if (player.Health <= 0) break; 
            }
            player.IsDefending = false; 
            player.RegenerateEnergy(); 
            Thread.Sleep(2000);
        }
        
        private void LevelComplete()
        {
            Console.Clear(); 
            PrintWithColor("SEVIYE TAMAMLANDI!", ConsoleColor.Green); 
            Console.WriteLine(); 
            int goldReward = currentLevel * 25; 
            player.Gold += goldReward;
            Console.WriteLine($"Kazanilan Altin: +{goldReward}"); 
            Console.WriteLine($"Kazanilan XP: +{currentLevel * 10}"); 
            Console.WriteLine($"Odul: {GetLevelReward()}");
            
            if (player.Experience >= player.ExperienceToNextLevel) 
            { 
                player.LevelUp(); 
                PrintWithColor($"TEBRIKLER! Seviye atladin: {player.Level}", ConsoleColor.Magenta);
                Console.WriteLine($"+{player.MaxHealth / 10} Maksimum Can"); 
                Console.WriteLine($"+{player.AttackPower / 5} Saldiri Gucu"); 
            }
            
            inventory.Add(GenerateLoot()); 
            Console.Write("\nSonraki seviyeye gecmek için bir tusa basin..."); 
            Console.ReadKey(); 
            currentLevel++;
            player.Health = player.MaxHealth; 
            player.Energy = player.MaxEnergy;
        }
        
        private void GameOver()
        {
            Console.Clear(); 
            PrintWithColor("OYUN BITTI", ConsoleColor.Red); 
            Console.WriteLine();
            Console.WriteLine($"Kahraman: {player.Name}"); 
            Console.WriteLine($"Son Seviye: {player.Level}"); 
            Console.WriteLine($"Toplam Altin: {player.Gold}");
            Console.WriteLine($"Yenilen Dusman: {player.EnemiesDefeated}"); 
            Console.WriteLine($"Oyun Suresi: {player.PlayTime.TotalMinutes:F0} dakika");
            Console.WriteLine($"En Yüksek Seviye: {currentLevel}"); 
            Console.WriteLine("\n========================================");
            Console.WriteLine("Bastan baslamak ister misin?"); 
            Console.WriteLine("1. Yeniden Baslat"); 
            Console.WriteLine("2. Çikis"); 
            
            string choice = Console.ReadLine();
            if (choice == "1") 
            { 
                player = null; 
                enemies.Clear(); 
                inventory.Clear(); 
                currentLevel = 1; 
                StartGame(); 
            } 
            else 
                isGameRunning = false;
        }
        
        private void SaveAndQuit() 
        { 
            Console.Clear(); 
            PrintWithColor("OYUN KAYDEDILIYOR...", ConsoleColor.Yellow);
            Console.WriteLine($"Oyun kaydedildi: {player.Name}_Level{currentLevel}.sav"); 
            Console.WriteLine("Bir sonraki oyunda kaldigin yerden devam edebilirsin!");
            Thread.Sleep(2000); 
            isGameRunning = false; 
        }
        
        // Yardimci metodlar
        private int CalculateDamage(int attack, int defense) 
        { 
            int damage = random.Next(attack - 2, attack + 3); 
            damage -= defense / 3; 
            return Math.Max(1, damage); 
        }
        
        private string GetHealthBar(int current, int max, int length) 
        { 
            int filled = (int)((double)current / max * length); 
            return new string('#', filled) + new string('-', length - filled); 
        }
        
        private ConsoleColor GetItemColor(ItemType type) 
        { 
            return type switch 
            { 
                ItemType.Potion => ConsoleColor.Green, 
                ItemType.Weapon => ConsoleColor.Red,
                ItemType.Armor => ConsoleColor.Blue, 
                ItemType.Quest => ConsoleColor.Magenta, 
                _ => ConsoleColor.White 
            }; 
        }
        
        private Item GenerateLoot() 
        { 
            string[] potions = { "Kücük Iksir", "Orta Iksir", "Büyük Iksir", "Enerji Iksiri" };
            string[] weapons = { "Demir Kiliç", "Çelik Balta", "Elven Hancer", "Ejderha Kiliçi" }; 
            string[] armors = { "Deri Zirh", "Demir Zirh", "Ejderha Zirhi", "Büyülü Cüppe" };
            
            ItemType[] types = { ItemType.Potion, ItemType.Weapon, ItemType.Armor }; 
            ItemType randomType = types[random.Next(types.Length)];
            
            string name = randomType switch 
            { 
                ItemType.Potion => potions[random.Next(potions.Length)], 
                ItemType.Weapon => weapons[random.Next(weapons.Length)],
                ItemType.Armor => armors[random.Next(armors.Length)], 
                _ => "Bilinmeyen Esya" 
            };
            
            string description = randomType switch 
            { 
                ItemType.Potion => "Cani 30-50 yeniler", 
                ItemType.Weapon => $"Saldiri +{random.Next(3, 8)}",
                ItemType.Armor => $"Savunma +{random.Next(2, 6)}", 
                _ => "Ozel esya" 
            }; 
            
            return new Item(name, randomType, 1, description); 
        }
        
        private string GetLevelReward() 
        { 
            string[] rewards = { 
                "Efsanevi Kiliç Parçasi", 
                "Antik Kalkan", 
                "Degerli Tas", 
                "Kayip Büyü Kitabi",
                "Gizli Oda Anahtari", 
                "Büyülü Ok", 
                "Nadir Iksir" 
            }; 
            
            return rewards[random.Next(rewards.Length)]; 
        }
        
        private void PrintWithColor(string text, ConsoleColor color) 
        { 
            Console.ForegroundColor = color; 
            Console.WriteLine(text); 
            Console.ResetColor(); 
        }
    }
    
    // Ana Program
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "TERMINAL RPG - EPIK MACERA";
            Console.ForegroundColor = ConsoleColor.Cyan;
            GameEngine game = new GameEngine();
            game.StartGame();
        }
    }
}