using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace PRB99.ASN.PokémonBattleSim
{
    class Program
    {
        #region Startgame
        /// <summary>
        /// The main entry point of the application, here we run the initialisation, execution and finish of the game.
        /// </summary>
        /// <param name="args">Arguments passed to the application from command line (not used for this game).</param>
        static void Main(string[] args)
        {
            //Trainer trainer1 = TrainerSetup();
            List<Item> items = new List<Item>(12);
            Trainer trainer1 = new Trainer("trainer", new List<Pokémon>(), items);
            Trainer trainer2 = TrainerSetup();
            int activePokémonIndex1 = 0;
            int activePokémonIndex2 = 0;
            Tuple<char, int> action1;
            Tuple<char, int> action2;

            // Loop while both trainer's Pokémon are alive.
            while (!(AllPokémonUnconsciousnessCheck(trainer1.Pokémon) || AllPokémonUnconsciousnessCheck(trainer2.Pokémon)))
            {
                action1 = PlayerSelection(trainer1, trainer1.Pokémon[activePokémonIndex1]); // Let trainer 1 select an action.
                action2 = PlayerSelection(trainer2, trainer2.Pokémon[activePokémonIndex2]); // Let trainer 2 select an action.
                ResolveRound(trainer1, trainer2, trainer1.Pokémon[activePokémonIndex1], trainer2.Pokémon[activePokémonIndex2], action1, action2); // Resolve the round.
                AnnouncePokémonConsciousness(trainer1, trainer2, ref activePokémonIndex1, ref activePokémonIndex2);
            }

            DetermineWinner(trainer1, trainer2);
            Console.WriteLine("Press enter to exit...");
            Console.ReadLine();
        }
        #endregion

        #region File IO
        /// <summary>
        /// Fetches a move from from the Moves.txt file based on a given index.
        /// </summary>
        /// <param name="index">The index of the desired move.</param>
        /// <returns></returns>
        static Move MoveFromFile(int index)
        {
            Move move;
            string[] lines = File.ReadAllLines("Moves.txt"); // I am not a fan of doing it this way, we should wrap the reading step in an object so we can load the file, parse it into an array or list of moves and keep that object in memory. This would save a lot of time and excessive read operations. Reading is worse for a HDD than it is for an SSD. With writing it's the opposite.
            string[] properties = lines[index].Split(',');

            string sort = properties[0];
            string name = properties[1];
            Type type = (Type)int.Parse(properties[2]);
            int power = int.Parse(properties[3]);
            int accuracy = int.Parse(properties[4]);
            int powerPoints = int.Parse(properties[5]);
            bool makesContact = bool.Parse(properties[6]);

            if (sort == "D") move = new DamageMove(name, type, power, accuracy, powerPoints, makesContact);
            else move = new HealingMove(name, type, power, accuracy, power, makesContact);

            return move;
        }

        /// <summary>
        /// Fetches a Pokémon from the Pokemon.txt file based on a given index.
        /// </summary>
        /// <param name="index">The index of the line that contains the desired Pokémon in the file.</param>
        /// <returns>A new Pokémon object that contains the properties loaded from the file.</returns>
        static Pokémon PokémonFromFile(int index)
        {
            //try
            //{
                string[] lines = File.ReadAllLines("Pokemon.txt");
                string[] properties = lines[index].Split(',');

                string name = properties[0];
                Type type = (Type)int.Parse(properties[1]);
                int healthPoints = int.Parse(properties[2]);
                int attack = int.Parse(properties[3]);
                int defense = int.Parse(properties[4]);
                int speed = int.Parse(properties[5]);
                List<Move> moves = Array.ConvertAll(properties[6].Split(' '), moveIndex => MoveFromFile(int.Parse(moveIndex))).ToList();

                return new Pokémon(name, type, healthPoints, attack, defense, speed, moves);
            //}
            //catch (Exception exception)
            //{
            //    Console.WriteLine(exception.Message);
            //}
        }

        /// <summary>
        /// Fetches an item from the Items.txt file based on a given index.
        /// </summary>
        /// <param name="index">The index of the line that contains the desired item in the file.</param>
        /// <returns>A new Item object that contains the properties loaded from the file.</returns>
        static Item ItemFromFile(int index)
        {
            Item item;
            string[] lines = File.ReadAllLines("Items.txt");
            string[] properties = lines[index].Split(',');

            string sort = properties[0];
            string name = properties[1];
            int power = int.Parse(properties[2]);
            string description = properties[3];

            if (sort == "D") item = new DamageItem(name, power, description);
            else item = new HealingItem(name, power, description);

            return item;
        }
        #endregion

        #region Overviews
        /// <summary>
        /// Prints an overview of the Pokémon that exist in the Pokemon.txt file and highlights one Pokémon based on the given index.
        /// </summary>
        /// <param name="index">The index of the Pokémon to highlight and show the details of.</param>
        static void PokémonOverview(int index)
        {
            int pokémonCount = File.ReadAllLines("Pokemon.txt").Length;
            for (int i = 0; i < pokémonCount; i++)
            {
                Pokémon pokémon = PokémonFromFile(i);
                Console.WriteLine(i+1 + ")" + new string(' ', (i+1).ToString().Length % 6) + pokémon.GetInfo());
                if (i == index) Console.WriteLine(pokémon.GetMovesBattleInfo());
            }
        }

        /// <summary>
        /// Shows an overview of the items available in the Items.txt file and shows the details of the item based on the provided index.
        /// </summary>
        /// <param name="index">The index of the item that should be selected.</param>
        static void ItemOverview(int index)
        {
            Console.Clear();
            int itemCount = File.ReadAllLines("Items.txt").Length;
            for (int i = 0; i < itemCount; i++)
            {
                Item item = ItemFromFile(i);
                Console.WriteLine(i+1 + ") " + item.GetInfo());
                if (i == index) Console.WriteLine("\n   " + item.Description + '\n'); // I ran out of time to redesign the printing to the console, so even tho it's functional, it might not look all that appealing.
            }
        }
        #endregion

        #region User input
        /// <summary>
        /// Ask for confirmation to the user if he wants to select the provided Pokémon.
        /// </summary>
        /// <param name="index">The index of the selected Pokémon.</param>
        /// <param name="pokémon">A list of Pokémon out of which one has to be confirmed to be chosen.</param>
        static void ConfirmPokémon(int index, ref List<Pokémon> pokémon)
        {
            bool validResponse = true;
            while(true){
                Console.Clear();
                PokémonOverview(index);
                if(!validResponse) Console.WriteLine("Please enter a valid response.");
                Console.Write("Do you want to select this Pokémon (yes/no)?");
                string response = Console.ReadLine();
                switch (response)
                {
                    case "y":
                    case "yes":
                        pokémon.Add(PokémonFromFile(index));
                        return;
                    case "n":
                    case "no":
                        return;
                    default:
                        validResponse = false;
                        break;
                }
                //if(validResponse = response == "yes" || response == "y")  pokémon.Add(PokémonFromFile(index));
                //else if(response == "no" || response == "n") return;
                //else validResponse = false;
            }
        }

        /// <summary>
        /// Gives the user the ability to select a Pokémon.
        /// </summary>
        /// <param name="trainerName">The name of the user that should be displayed on screen during Pokémon selection.</param>
        /// <returns></returns>
        static List<Pokémon> SelectPokémon(string trainerName)
        {
            List<Pokémon> pokémon = new List<Pokémon>();
            //int response = -1;
            do
            {
                Console.Clear();
                PokémonOverview(-1);
                Console.WriteLine();
                Console.Write("Trainer " + trainerName + ", what pokémon would you like to select (0 is to stop selecting)?");
                try
                {
                    int response = int.Parse(Console.ReadLine());
                    if (response == 0 && pokémon.Count>0) return pokémon;
                    int pokémonCount = File.ReadAllLines("Pokemon.txt").Length;
                    if (response >= 0 && response < pokémonCount) ConfirmPokémon(response - 1, ref pokémon);
                    else throw new ArgumentOutOfRangeException("The input has to be between 1 and " + pokémonCount + ".");
                }
                catch (Exception exception)
                {
                    Console.WriteLine(exception.Message);
                }
            }
            while (pokémon.Count < 6);
            return pokémon;
        }

        /// <summary>
        /// Lets the user confirm if they want to select an item before it gets added to their inventory.
        /// </summary>
        /// <param name="index">The index of the item the user needs to confirm.</param>
        /// <param name="items">The list of items the user can pick from.</param>
        static void ConfirmItem(int index, ref List<Item> items)
        {
            bool validResponse = true;
            while (true)
            {
                ItemOverview(index);
                if (!validResponse) Console.WriteLine("Please enter a valid response.");
                Console.Write("Do you want to select this item (yes/no)?");
                string response = Console.ReadLine();
                if (response == "yes" || response == "y")
                {
                    items.Add(ItemFromFile(index));
                    return;
                }
                else if (response == "no" || response == "n") return;
                else validResponse = false;
            }
        }

        /// <summary>
        /// Lets the user select an item.
        /// </summary>
        /// <param name="trainerName">The displayed name of the user who is picking items.</param>
        /// <returns></returns>
        static List<Item> SelectItems(string trainerName)
        {
            List<Item> items = new List<Item>();
            do
            {
                try
                {
                    ItemOverview(-1);
                    Console.WriteLine("Trainer " + trainerName + ", what item would you like to select (0 to stop selecting)?");
                    int input = int.Parse(Console.ReadLine());
                    if (input == 0) return items;
                    int itemCount = File.ReadAllLines("Items.txt").Length;
                    if (input > 0 && input < itemCount) ConfirmItem(input, ref items);
                    else throw new ArgumentOutOfRangeException("The input has to be between 1 and " + itemCount + ".");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a number");
                }
                catch (Exception exception)
                {
                    Console.WriteLine(exception.Message);
                    //Console.WriteLine("Please enter a number");
                }
            }
            while (items.Count < 10);
            return items;
        }

        /// <summary>
        /// Requests a name of the user, and keeps asking until a name is provided that isn't empty (contains at least a-Z, 0-9 or any character that isn't considered blank like spaces, tabs, ...).
        /// </summary>
        /// <returns></returns>
        static string GetTrainerName()
        {
            Console.Clear();
            Console.Write("What's your name, trainer? ");
            string name = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Please enter a valid name!");
                name = Console.ReadLine();
            }
            return name;
        }

        /// <summary>
        /// Sets up a new Trainer object by asking for input on the console.
        /// </summary>
        /// <returns>A new Trainer object with a given name, Pokémon and items.</returns>
        static Trainer TrainerSetup()
        {
            Trainer trainer = new Trainer();
            try
            {
                trainer.Name = GetTrainerName();
                trainer.Pokémon = SelectPokémon(trainer.Name);
                trainer.Items = SelectItems(trainer.Name);
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.Message);
            }
            return trainer;

        }

        /// <summary>
        /// Lets the trainer select a move.
        /// </summary>
        /// <param name="trainer">The trainer whose turn it is to select a move.</param>
        /// <param name="pokémon">The Pokémon that will perform the move.</param>
        /// <returns>The index of the chosen move.</returns>
        static int MoveSelection(Trainer trainer, Pokémon pokémon)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("Trainer " + trainer.Name + ", what move would you like to do?");
                    Console.WriteLine(pokémon.GetMovesBattleInfo());
                    string response = Console.ReadLine();
                    int input = int.Parse(response) - 1;
                    if (input < 0 || input >= pokémon.Moves.Count) throw new ArgumentOutOfRangeException("The input has to be a value between 1 and " + pokémon.Moves.Count + ".");
                    if (pokémon.Moves[input].PowerPoints == 0) throw new Exception();
                    return input;
                }
                catch
                {
                    Console.WriteLine("Invalid input!");
                }
            }
        }

        /// <summary>
        /// Lets the given trainer select an item.
        /// </summary>
        /// <param name="trainer">The trainer that has to select an item.</param>
        /// <returns>The index of the selected item.</returns>
        static int ItemSelection(Trainer trainer)
        {
            int input = 0;
            while (trainer.Items.Count < 10)
            {
                try
                {
                    Console.WriteLine("Trainer " + trainer.Name + ", what item would you like to use?");
                    Console.WriteLine(trainer.GetItemsBattleInfo());
                    input = int.Parse(Console.ReadLine())-1;
                    if (input < 0 || input > trainer.Items.Count) throw new ArgumentOutOfRangeException();
                    if (trainer.Items.Count>0) return input;
                }
                catch
                {
                    Console.WriteLine("Invalid input!");
                }
            }
            return input;
        }

        /// <summary>
        /// Lets the user select an action.
        /// </summary>
        /// <param name="trainer">The trainer that can select an action.</param>
        /// <param name="pokémon">The Pokémon that will perform the action.</param>
        /// <returns>The index of the by the user given action.</returns>
        static int ActionSelection(Trainer trainer, Pokémon pokémon)
        {
            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("Trainer " + trainer.Name + ", what would you like to do?");
                    Console.WriteLine("1) Do Move");
                    Console.WriteLine("2) Use Item");
                    int input = int.Parse(Console.ReadLine());
                    if(input==1) if(pokémon.Moves.Sum(move => move.PowerPoints) == 0) throw new Exception("The Pokémon is out of moves."); // If we use && instead of two if statements, the return becomes unreachable.
                    else if (input == 2) if(trainer.Items.Count == 0) throw new Exception("You are out of items.");
                    else throw new ArgumentOutOfRangeException("You have to enter either 1 or 2.");
                    return input;
                }
                catch (Exception exception)
                {
                    Console.Write(exception.Message);
                    Console.ReadLine();
                }
            }
        }

        /// <summary>
        /// Lets the player choose between a move or an item.
        /// </summary>
        /// <param name="trainer">The trainer who is chosing the action.</param>
        /// <param name="pokémon">The Pokémon that will perform the action.</param>
        /// <returns></returns>
        static Tuple<char, int> PlayerSelection(Trainer trainer, Pokémon pokémon)
        {
            if (ActionSelection(trainer, pokémon) == 1) return new Tuple<char, int>('M', MoveSelection(trainer, pokémon));
            else return new Tuple<char, int>('I', ItemSelection(trainer));
        }
        #endregion

        #region Information logging
        /// <summary>
        /// Prints the battle information to the console.
        /// </summary>
        /// <param name="trainer1">The first trainer.</param>
        /// <param name="trainer2">The second trainer.</param>
        /// <param name="pokémon1">The first trainer's Pokémon.</param>
        /// <param name="pokémon2">The second trainer's Pokémon.</param>
        static void PrintBattleInfo(Trainer trainer1, Trainer trainer2, Pokémon pokémon1, Pokémon pokémon2)
        {
            Console.Clear(); // I have yet to redesign these prints to make them more pretty.
            Console.WriteLine(trainer1.Name + " ("+ trainer1.Pokémon.Where(pokémon=>pokémon.HealthPoints>0).Count() + ")");
            Console.WriteLine(pokémon1.GetPokémonBattleInfo());
            Console.WriteLine();
            Console.WriteLine(trainer2.Name + " (" + trainer2.Pokémon.Where(pokémon => pokémon.HealthPoints > 0).Count() + ")");
            Console.WriteLine(pokémon2.GetPokémonBattleInfo());
        }

        /// <summary>
        /// Prints an updated version of the battle information.
        /// </summary>
        /// <param name="trainer1">The first trainer.</param>
        /// <param name="trainer2">The second trainer.</param>
        /// <param name="pokémon1">The first Pokémon.</param>
        /// <param name="pokémon2">The second Pokémon.</param>
        static void UpdateBattleInfo(Trainer trainer1, Trainer trainer2, Pokémon pokémon1, Pokémon pokémon2)
        {
            PrintBattleInfo(trainer1, trainer2, pokémon1, pokémon2);
            Console.ReadKey();
            Console.Clear();
        }
        #endregion

        #region Resolving Rounds
        /// <summary>
        /// When two players chose to do a move, the Pokémon who can do his move first gets determined based on the speed.
        /// </summary>
        /// <param name="trainer1">The first trainer.</param>
        /// <param name="trainer2">The second trainer.</param>
        /// <param name="pokémon1">The first Pokémon.</param>
        /// <param name="pokémon2">The second Pokémon.</param>
        /// <param name="moveIndex1">The index of the first Pokémon's move.</param>
        /// <param name="moveIndex2">The index of the second Pokémon's move.</param>
        static void ResolvingMovesRound(Trainer trainer1, Trainer trainer2, Pokémon pokémon1, Pokémon pokémon2, int moveIndex1, int moveIndex2)
        {
            if (pokémon1.Speed >= pokémon2.Speed)
            {
                Console.WriteLine(pokémon1.DoMove(moveIndex1, pokémon2));
                UpdateBattleInfo(trainer1, trainer2, pokémon1, pokémon2);
                if (pokémon1.HealthPoints == 0) return;
                Console.WriteLine(pokémon2.DoMove(moveIndex2, pokémon1));
                UpdateBattleInfo(trainer1, trainer2, pokémon1, pokémon2);
            }
            else
            {
                Console.WriteLine(pokémon2.DoMove(moveIndex2, pokémon1));
                UpdateBattleInfo(trainer1, trainer2, pokémon1, pokémon2);
                if (pokémon2.HealthPoints == 0) return;
                Console.WriteLine(pokémon1.DoMove(moveIndex1, pokémon2));
                UpdateBattleInfo(trainer1, trainer2, pokémon1, pokémon2);
            }
        }

        /// <summary>
        /// When two trainers decide to use an item the trainer who can use their item first gets chosen randomly.
        /// </summary>
        /// <param name="trainer1">The first trainer.</param>
        /// <param name="trainer2">The second trainer.</param>
        /// <param name="pokémon1">The first Pokémon.</param>
        /// <param name="pokémon2">The second Pokémon.</param>
        /// <param name="moveIndex1">The index of the first Pokémon's item.</param>
        /// <param name="moveIndex2">The index of the second Pokémon's item.</param>
        static void ResolvingItemsRound(Trainer trainer1, Trainer trainer2, Pokémon pokémon1, Pokémon pokémon2, int itemIndex1, int itemIndex2)
        {
            try
            {
                int r = new Random().Next(1);
                if (r == 0)
                {
                    Console.WriteLine(trainer1.UseItem(itemIndex1, pokémon1, pokémon2));
                    UpdateBattleInfo(trainer1, trainer2, pokémon1, pokémon2);
                    if (pokémon1.HealthPoints == 0) return;
                    Console.WriteLine(trainer2.UseItem(itemIndex2, pokémon2, pokémon1));
                    UpdateBattleInfo(trainer1, trainer2, pokémon1, pokémon2);
                }
                else
                {
                    Console.WriteLine(trainer2.UseItem(itemIndex2, pokémon2, pokémon1));
                    UpdateBattleInfo(trainer1, trainer2, pokémon1, pokémon2);
                    if (pokémon2.HealthPoints == 0) return;
                    Console.WriteLine(trainer1.UseItem(itemIndex1, pokémon1, pokémon2));
                    UpdateBattleInfo(trainer1, trainer2, pokémon1, pokémon2);
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine("Invalid input!");
                Console.ReadLine();
            }
        }

        /// <summary>
        /// Resolves the round in case one trainer chose to perform a move and the other chose to use an item.
        /// </summary>
        /// <param name="trainer1">The first trainer.</param>
        /// <param name="trainer2">The second trainer.</param>
        /// <param name="pokémon1">The first Pokémon.</param>
        /// <param name="pokémon2">The second Pokémon.</param>
        /// <param name="itemIndex">The index of the chosen item.</param>
        /// <param name="moveIndex">The index of the chosen move.</param>
        /// <param name="firstTrainerUsedItem">The value determining if it's the first player who's using the item or the second. If the value is true, the first user is using an item and the second a move, if it's false it's the other way around.</param>
        static void ResolvingMoveItemRound(Trainer trainer1, Trainer trainer2, Pokémon pokémon1, Pokémon pokémon2, int itemIndex, int moveIndex, bool firstTrainerUsedItem)
        {
            try
            {
                if (firstTrainerUsedItem)
                {
                    Console.WriteLine(trainer1.UseItem(itemIndex, pokémon1, pokémon2));
                    UpdateBattleInfo(trainer1, trainer2, pokémon1, pokémon2);
                    if (pokémon2.HealthPoints == 0) return;
                    Console.WriteLine(pokémon2.DoMove(moveIndex, pokémon1));
                }
                else
                {
                    Console.WriteLine(trainer1.UseItem(itemIndex, pokémon1, pokémon2));
                    UpdateBattleInfo(trainer1, trainer2, pokémon1, pokémon2);
                    if (pokémon1.HealthPoints == 0) return;
                    Console.WriteLine(pokémon2.DoMove(moveIndex, pokémon1));
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine("Invalid input!");
                Console.ReadLine();
            }
        }

        /// <summary>
        /// Resolves the selection round so both players can make a selection.
        /// </summary>
        /// <param name="trainer1">The first trainer.</param>
        /// <param name="trainer2">The second trainer.</param>
        /// <param name="pokémon1">The first Pokémon.</param>
        /// <param name="pokémon2">The second Pokémon.</param>
        /// <param name="firstTrainerSelecting">A value that determines if the first trainer is selecting or the second.</param>
        /// <returns>The action chosen by the selecting trainer.</returns>
        static Tuple<char, int> ResolvingPlayerSelectionRound(Trainer trainer1, Trainer trainer2, Pokémon pokémon1, Pokémon pokémon2, bool firstTrainerSelecting)
        {
            PrintBattleInfo(trainer1, trainer2, pokémon1, pokémon2);
            if (firstTrainerSelecting) return PlayerSelection(trainer1, pokémon1);
            else return PlayerSelection(trainer2, pokémon2);
        }

        /// <summary>
        /// Resolves the current round so the game can advance to the next round.
        /// </summary>
        /// <param name="trainer1">The first trainer.</param>
        /// <param name="trainer2">The second trainer.</param>
        /// <param name="pokémon1">The first Pokémon.</param>
        /// <param name="pokémon2">The second Pokémon.</param>
        /// <param name="action1">The first action to perform in this round.</param>
        /// <param name="action2">The second action to perform in this round.</param>
        static void ResolveRound(Trainer trainer1, Trainer trainer2, Pokémon pokémon1, Pokémon pokémon2, Tuple<char, int> action1, Tuple<char, int> action2)
        {
            if(action1.Item1 != action2.Item1) ResolvingMoveItemRound(trainer1, trainer2, pokémon1, pokémon2, action1.Item2, action2.Item2, action1.Item1 == 'I');
            else if (action1.Item1 == 'M') ResolvingMovesRound(trainer1, trainer2, pokémon1, pokémon2, action1.Item2, action2.Item2);
            else ResolvingItemsRound(trainer1, trainer2, pokémon1, pokémon2, action1.Item2, action2.Item2); // If you think I am making a logical error here, think twice, because we checked if they're the same already so we don't need to check if both of them are I or M. We know if one of the two is that they both are either way.
        }

        /// <summary>
        /// Announces that a new Pokémon is sent out.
        /// </summary>
        /// <param name="trainer">The trainer of which the Pokémon was sent out.</param>
        /// <param name="activePokémonIndex">The index of the Pokémon that was sent out.</param>
        static void AnnouncePokémon(Trainer trainer, int activePokémonIndex) // In the explanation there is an inconsistency between Pokémon and Pokémon between the class diagram and the given strings to write to console. I don't know if I am supposed to name everything "Pokémon" or "Pokémon", I am only doing either one but not alternating like in the example because I want absolute consistency.
        {
            if (activePokémonIndex > 0 && activePokémonIndex < trainer.Pokémon.Count) Console.WriteLine("Trainer " + trainer.Name + " sent out " + trainer.Pokémon[activePokémonIndex].Name + "!"); // The reason I am not using $"{}" is because that notation is not yet supported in C# 4.
        }
        #endregion

        #region Consciousness Checks
        /// <summary>
        /// Checks if a Pokémon of a trainer went unconscious based on a given index.
        /// </summary>
        /// <param name="trainer">The trainer of which to check the Pokémon.</param>
        /// <param name="index">The index of the active Pokémon.</param>
        /// <returns>True if the Pokémon has fainted.</returns>
        static bool PokémonConsciousnessCheck(Trainer trainer, ref int index)
        {
            bool unconscious = trainer.Pokémon[index].HealthPoints == 0 && index < trainer.Pokémon.Count;
            //if (unconscious) index++;
            if (unconscious) ChooseNextPokémon(trainer, ref index); // ToDo: implement a check for the other player to end the game early before letting player 1 pick in case the other player is dead anyways.

            return unconscious;
        }

        static void ChooseNextPokémon(Trainer trainer, ref int index)
        {
            if (AllPokémonUnconsciousnessCheck(trainer.Pokémon)) return;
            trainer.Pokémon = trainer.Pokémon.Where(pokémon => pokémon.HealthPoints != 0).ToList();
            int activeIndex = -1;
            RemainingPokémonOverview(trainer, activeIndex);
            while (true)
            {
                try
                {
                    Console.WriteLine("Trainer "+ trainer.Name +", choose your next Pokémon. Enter a value between " + 1 + " and " + trainer.Pokémon.Count + ".");
                    activeIndex = int.Parse(Console.ReadLine()) -1;
                    RemainingPokémonOverview(trainer, activeIndex);
                    Console.WriteLine("Do you want to select this Pokémon? (yes / no)");
                    string response = Console.ReadLine();

                    if (response == "yes" || response == "y")
                    {
                        index = activeIndex;
                        return;
                    }
                }
                catch
                {
                    Console.WriteLine("Invalid input");
                }
            }
        }

        static void RemainingPokémonOverview(Trainer trainer, int activeIndex)
        {
            Console.Clear();
            for (int i = 0; i < trainer.Pokémon.Count; i++)
            {
                Pokémon pokémon = trainer.Pokémon[i];                
                Console.WriteLine(i + 1 + ")" + new string(' ', (i + 1).ToString().Length % 6) + pokémon.GetInfo());
                if (i == activeIndex) Console.WriteLine(pokémon.GetMovesBattleInfo());
            }
        }

        /// <summary>
        /// Checks if the given trainer's active Pokémon is conscious or not. If the Pokémon fainted a message gets written to the console to announce this.
        /// </summary>
        /// <param name="trainer1">The first trainer.</param>
        /// <param name="trainer2">The second trainer.</param>
        /// <param name="index1">The index of the first trainer's active Pokémon.</param>
        /// <param name="index2">The index of the second trainer's active Pokémon.</param>
        static void AnnouncePokémonConsciousness(Trainer trainer1, Trainer trainer2, ref int index1, ref int index2)
        {
            if (PokémonConsciousnessCheck(trainer1, ref index1)) AnnouncePokémon(trainer1, index1);
            if (PokémonConsciousnessCheck(trainer2, ref index2)) AnnouncePokémon(trainer2, index2);
        }

        /// <summary>
        /// Checks if all Pokémon in a given list are unconscious or not.
        /// </summary>
        /// <param name="pokémon">The list of Pokémon to check unconsciousness of.</param>
        /// <returns>True if all Pokémon have fainted.</returns>
        static bool AllPokémonUnconsciousnessCheck(List<Pokémon> pokémon)
        {
            return pokémon.Sum(p => p.HealthPoints) == 0;
        }
        #endregion

        #region Endgame

        /// <summary>
        /// Logs the result of the played battle and writes who defeated who to "Log.txt".
        /// </summary>
        /// <param name="trainer1">The first trainer.</param>
        /// <param name="trainer2">The second trainer.</param>
        /// <param name="winner">The trainer who won the game.</param>
        static void LogBattleResult(Trainer trainer1, Trainer trainer2, Trainer winner)
        {
            string now = DateTime.Now.ToString();
            File.AppendAllText("Log.txt", "["+now+"] Trainer "+trainer1.Name+" vs Trainer "+trainer2.Name+" / Winner Trainer "+winner.Name+Environment.NewLine);
        }

        /// <summary>
        /// Determines the winner of the game.
        /// </summary>
        /// <param name="trainer1">The first trainer that participated.</param>
        /// <param name="trainer2">The second trainer that participated.</param>
        static void DetermineWinner(Trainer trainer1, Trainer trainer2)
        {
            Trainer winner;
            Trainer loser;
            if (AllPokémonUnconsciousnessCheck(trainer1.Pokémon))
            {
                winner = trainer2;
                loser = trainer1;
            }
            else
            {
                winner = trainer1;
                loser = trainer2;
            }
            LogBattleResult(trainer1, trainer2, winner);
            Console.WriteLine("Trainer " + winner.Name + " defeated Trainer " + loser.Name + "!");
        }

        #endregion
    }
}
