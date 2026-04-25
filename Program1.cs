using System;
using System.Collections.Generic;

namespace progect
{

    class Program1
    {
        static Dictionary<string,int> stats =new Dictionary<string, int>{["hp"] =100,["gold"] =0,["damage"]=8,["max_hp"]=100};
        static string name;
        static void Main()
        {
            Console.WriteLine("введите имя");
            name=Console.ReadLine();
          Stats();
          Choise();
        }
        //print()
        static void Stats()
        {
            Console.WriteLine(name+"ваша статистика");

            Console.WriteLine("hp"+stats["hp"]+"|  "+"damage"+stats["damage"]+"|  "+"gold"+stats["gold"]+"|  ");

        }
        // первый выбор игрока
        static void Choise()
        {
            Stats();
            Console.WriteLine("вы на развилке Выбирайте пойти налево 1. или направо 2.");
            string choice=Console.ReadLine();
            switch(choice)
            {
                case "1":
                Choise1_treasure_glade();
                break;
                case "2":
                 dererw();

                break;
                default:
                Console.WriteLine("Ошибка: Вы ввели неверную команду. Попробуйте еще раз.");
                Choise(); // Запускаем функцию выбора заново (рекурсия)
                break;

            }
        

        }
        //сокровище на поляне
             static void Choise1_treasure_glade()
        {
            Console.WriteLine("вы находитесь около поляна с цветами и там есть крест 1раскопать крест 2 Пойти направо");
            string choice=Console.ReadLine();
            switch(choice)
            {
                case "1":
                treasure();
                break;
                case "2":
                wolf_ataca();
                break;
                 default:
                Console.WriteLine("Ошибка: Вы ввели неверную команду. Попробуйте еще раз.");
                Choise1_treasure_glade(); // Запускаем функцию выбора заново (рекурсия)
                break;
            }
        
        }
        //функция для выдачи сокровища
             static void treasure()
        {
            Console.WriteLine("вы нашли сокровище получайте плюс 10 золота");
            stats["gold"]+=10;
            
            
           
        }
        //класс врага
            class Enemy

    {
        public int hp_enemy;
        public int damage_enemy;
        public int max;
        public string name_enemy;
        public int gold_p;

        public Enemy(int hp, int dmg, int max_dmg, string name,int gold)
{
    // Присваиваем значения полям класса, которые ты только что создал
    this.hp_enemy = hp;
    this.damage_enemy = dmg;
    this.max = max_dmg;
    this.name_enemy = name;
    this.gold_p=gold;
}
// ataca
        public void AttacaPlayer()
        {
            bool draca =true;
            while(draca)
            {
                Random rand =new Random();
                int damage_r =rand.Next(damage_enemy,max+1);
                int ataca_enemy=rand.Next(1,3);
                Console.WriteLine("1атака 2 блок");
                string choise_atata_player=Console.ReadLine();
                switch(choise_atata_player)
                {
                    case "1":
                    if(ataca_enemy==1)
                        {
                            hp_enemy-=stats["damage"];
                            stats["hp"]-=damage_r;
                        }
                         if(ataca_enemy==2)
                        {
                            hp_enemy-=stats["damage"]/3;
                            
                        }
                         break;
                             case "2":
                    if(ataca_enemy==1)
                        {
                            stats["hp"]-=damage_r/3;
                        }
                         if(ataca_enemy==2)
                        {
                            Console.WriteLine("никто не получает урон");

                        }
                 

                    break;

                }
                       Console.WriteLine($"ваше HP {stats["hp"]}");
                        Console.WriteLine($"HP вашего врага {hp_enemy}  ");
                if(hp_enemy<=0)
                    {
                        Console.WriteLine("You win");
                        draca=false;
                        stats["hp"]=stats["max_hp"];
                        stats["gold"]+=gold_p;
                    }
                else if(stats["hp"]<=0)
                    {
                        Console.WriteLine("Game ower");
                        draca=false;
                    }
            }

        }
        }
        static void wolf_ataca()
        {
            Enemy wolf =new Enemy(60,10,30,"wolf",10);
            wolf.AttacaPlayer();
            Choise();

        }  
        //
        static void dererw()
        {
            Console.WriteLine("Ты в деревне");
            Console.WriteLine("готов подойти к жителям и помочь им 1-да 2-нет");
            string choice=Console.ReadLine();
            switch(choice)
            {
                case "1":
                
                mega_wolf();
                break;
                case "2":
                wolf_ataca();
                break;
                default:
                Console.WriteLine("Ошибка: Вы ввели неверную команду. Попробуйте еще раз.");
                dererw(); // Запускаем функцию выбора заново (рекурсия)
                break;

            }
        }
        
        static void mega_wolf()
        {
                        Console.WriteLine("ataca");
                        Enemy wolf_mega =new Enemy(90,20,30,"wolf",15);
                        wolf_mega.AttacaPlayer();
     
        }

        
    }

        
    }
