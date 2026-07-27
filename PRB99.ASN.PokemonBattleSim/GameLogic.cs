using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PRB99.ASN.PokémonBattleSim
{
    /// <summary>
    /// An item that can be used by a trainer. Items can inflict damage or heal a Pokémon depending on what type they are. The power of an item determines by how much.
    /// </summary>
    public class Item
    {
        private int _power;

        public string Name { get; set; }
        public int Power
        {
            get { return _power; }
            set
            {
                if (value < 0 || value > 50) throw new ArgumentOutOfRangeException("The Pokémon power has to be a value between 0 and 50.");
                _power = value;
            }
        }
        public string Description { get; set; }

        /// <summary>
        /// The primary constructor for an Item object.
        /// </summary>
        /// <param name="name">The name of the item.</param>
        /// <param name="power">The power of the item.</param>
        /// <param name="description">A description of the item.</param>
        public Item(string name, int power, string description)
        {
            Name = name;
            Power = power;
            Description = description;
        }

        /// <summary>
        /// Gets the battle information of an item.
        /// </summary>
        /// <returns>The name of the item.</returns>
        public string GetItemBattleInfo()
        {
            return Name;
        }

        /// <summary>
        /// Gets general info about the item.
        /// </summary>
        /// <returns>A string consisting of the name of the item and it's power.</returns>
        public string GetInfo()
        {
            return Name + ", " + Power;
        }
    }

    public enum Type
    {
        Normal,
        Fire,
        Electric,
        Flying,
        Grass,
        Poison,
        Water,
        Dark
    }

    public class Move
    {
        private int _power;
        private int _accuracy;
        private int _powerPoints;
        private int _maxPowerPoints;

        public string Name { get; set; }
        public Type Type { get; set; } // In C# we are allowed to give a property the exact same name as a class or other kind of type since it can derive if we want a property or type depending on the context. In case of emergency we can always use the "this" reference for methods (methods are non-static functions, thus they are performed on the instance of an object).
        public int Power
        {
            get { return _power; }
            set
            {
                if (value < 0 || value > 250) throw new ArgumentOutOfRangeException("The power has to be a value between 0 and 250.");
                _power = value;
            }
        }
        public int Accuracy
        {
            get { return _accuracy; }
            set
            {
                if (value < 30 || value > 100) throw new ArgumentOutOfRangeException("The accuracy has to be a value between 30 and 250.");
                _accuracy = value;
            }
        }
        public int PowerPoints
        {
            get { return _powerPoints; }
            set { _powerPoints = value >= 0 ? value : 0; }
        }
        public bool MakesContact { get; set; }

        /// <summary>
        /// The primary constructor for the Move object.
        /// </summary>
        /// <param name="name">The name of the move.</param>
        /// <param name="type">The type of the move.</param>
        /// <param name="power">The amount of power the move can provide.</param>
        /// <param name="accuracy">The accuracy of the move.</param>
        /// <param name="powerPoints">The amount of times the move can be used.</param>
        /// <param name="makesContact">Whether the move makes contact or not</param>
        public Move(string name, Type type, int power, int accuracy, int powerPoints, bool makesContact)
        {
            Name = name;
            Type = type;
            Power = power;
            Accuracy = accuracy;
            PowerPoints = powerPoints;
            _maxPowerPoints = PowerPoints;
            MakesContact = makesContact;
        }

        public string GetMoveBattleInfo(){
            return Name + ", " + PowerPoints + ", " + _maxPowerPoints + ", " + Type;
        }

        public string GetInfo()
        {
            return Name + ", " + Type.ToString() + ", " + Power + ", " + Accuracy +", "+ PowerPoints +", "+ MakesContact;
        }
    }

    public class Pokémon
    {
        private int _healthPoints;
        private int _maxHealthPoints;
        private List<Move> _moves;

        public string Name { get; set; }
        public Type Type { get; set; }
        public int HealthPoints
        {
            get { return _healthPoints; }
            set { _healthPoints = value >= 0 ? value <= _maxHealthPoints ? value : _maxHealthPoints : 0; }
        }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int Speed { get; set; }
        public List<Move> Moves
        {
            get { return _moves; }
            set
            {
                if (value.Count < 1 || value.Count > 4) throw new ArgumentException("The move count has to be between 1 and 4.");
                _moves = value;
            }
        }

        /// <summary>
        /// The primary constructor of the Pokémon object.
        /// </summary>
        /// <param name="name">The name of the Pokémon.</param>
        /// <param name="type">The Pokémon type.</param>
        /// <param name="healthPoints">The health points of the Pokémon. This will also be used to determine what the maximum health of the Pokémon is.</param>
        /// <param name="attack">The amount of damage the Pokémon can inflict.</param>
        /// <param name="defense">The amount of defense the Pokémon has.</param>
        /// <param name="speed">The speed of the Pokémon.</param>
        /// <param name="moves">A list of moves the Pokémon can perform.</param>
        public Pokémon(string name, Type type, int healthPoints, int attack, int defense, int speed, List<Move> moves)
        {
            Name = name;
            Type = type;
            _maxHealthPoints = healthPoints;
            HealthPoints = healthPoints;
            Attack = attack;
            Defense = defense;
            Speed = speed;
            Moves = moves;
        }

        /// <summary>
        /// Allows the Pokémon to make a move based on an index and a Pokémon that serves as a target for the move.
        /// </summary>
        /// <param name="moveIndex">The index of the chosen move to perform.</param>
        /// <param name="target">The target on which the move is performed.</param>
        /// <returns>The description of what the result of the perfomance is.</returns>
        public string DoMove(int moveIndex, Pokémon target)
        {
            Move move = Moves[moveIndex];
            string text;
            if (move is DamageMove) text = ((DamageMove)move).DoDamage(this, target); // I am using C# 4 so I have to manually cast it. In modern versions you can do (move is DamageMove damageMove) and use damageMove.
            else text=((HealingMove)move).DoHeal(this);
            move.PowerPoints--;
            return text;
        }

        /// <summary>
        /// Gets the battle info of the Pokémon.
        /// </summary>
        /// <returns>The name of the Pokémon and its remaining health points.</returns>
        public string GetPokémonBattleInfo()
        {
            return Name + " \nHP: " + HealthPoints;
        }

        /// <summary>
        /// Gets the Pokémon moves battle info.
        /// </summary>
        /// <returns>A string that describes the moves the Pokémon can perform duing battle.</returns>
        public string GetMovesBattleInfo()
        {
            string movesBattleInfo = "";
            for (int i = 0; i < Moves.Count; i++) movesBattleInfo += "   " + (i + 1) + ") " + Moves[i].GetMoveBattleInfo() + "\n";
            return movesBattleInfo;
        }

        /// <summary>
        /// Gets the info about a given Pokémon.
        /// </summary>
        /// <returns>A string containing a description of all the Pokémon properties except for the Pokémon moves.</returns>
        public string GetInfo()
        {
            return Name + " \tType: " + Type + "\tHP: " + HealthPoints + "\tAttack: " + Attack + "\tDefense: " + Defense + "\tSpeed: " + Speed;
        }
    }

    public class Trainer
    {
        private List<Pokémon> _pokémon;
        private List<Item> _items;

        public string Name { get; set; }
        public List<Pokémon> Pokémon
        {
            get { return _pokémon; }
            set
            {
                if (value.Count < 1 || value.Count > 6) throw new ArgumentException("The pokémon count has to be a value between 1 and 6.");
                _pokémon = value;
            }
        }
        public List<Item> Items
        {
            get { return _items; }
            set
            {
                if (value.Count > 10) throw new ArgumentException("The item count has to be lower than 10.");
                _items = value;
            }
        }

        public Trainer() { }
        public Trainer(string name, List<Pokémon> pokémon, List<Item> items)
        {
            Name = name;
            Pokémon = pokémon;
            Items = items;
        }

        /// <summary>
        /// Allows the trainer to use an item.
        /// </summary>
        /// <param name="itemIndex"></param>
        /// <param name="user"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public string UseItem(int itemIndex, Pokémon user, Pokémon target){
            if (itemIndex < 0 || itemIndex >= Items.Count) throw new ArgumentOutOfRangeException();
            Item item = Items[itemIndex];
            string text;
            if (item is DamageItem) text = ((DamageItem)item).DoDamage(user, target);
            else text = ((HealingItem)item).DoHeal(user);
            Items.Remove(item);
            return text;
        }

        public string GetItemsBattleInfo()
        {
            string itemsBattleInfo = "";
            for (int i = 0; i < Items.Count; i++) itemsBattleInfo += i + 1 + ") " + Items[i].GetItemBattleInfo();
            return itemsBattleInfo;
        }

        public string GetInfo()
        {
            string info = Name + ", " + Pokémon.Count + '\n';
            foreach (Pokémon pokémon in Pokémon) info += pokémon.GetInfo() + pokémon.GetMovesBattleInfo();
            return info;
        }
    }

    public interface IDagameable
    {
        string DoDamage(Pokémon user, Pokémon target);
    }

    public interface IHealable
    {
        string DoHeal(Pokémon user);
    }

    public class DamageMove : Move, IDagameable
    {
        public DamageMove(string name, Type type, int power, int accuracy, int powerPoints, bool makesContact)
            : base(name, type, power, accuracy, powerPoints, makesContact) { }

        public string DoDamage(Pokémon user, Pokémon target)
        {
            string message = user.Name + " used "+ Name+"! ";
            if (Accuracy > 85) target.HealthPoints -= (int)(0.5 * Power * (user.Attack / target.Defense)) + 1; // I don't know what value to compare the accuracy to, the explanation is especially vague on this part. I also have no idea where to apply makesContact! I can't start making things up when asked to follow guidelines.
            else message = user.Name+"'s attack missed!";
            if (target.HealthPoints == 0) message = target.Name+" Fainted!";
            return message;
        }
    }

    /// <summary>
    /// A pokémon can use a Move to heal.
    /// </summary>
    public class HealingMove : Move, IHealable
    {
        /// <summary>
        /// The primary constructor for the HealingMove object. All parameters get forwarded to the base constructor, the Move object.
        /// </summary>
        /// <param name="name">The name of the move.</param>
        /// <param name="type">The type of the move.</param>
        /// <param name="power">The amount of power the move can provide.</param>
        /// <param name="accuracy">The accuracy of the move.</param>
        /// <param name="powerPoints">The amount of times the move can be used.</param>
        /// <param name="makesContact">Whether the move makes contact or not</param>
        /// <remarks>The HealingMove object does not have any unique properties over Move. It only adds a method.</remarks>
        public HealingMove(string name, Type type, int power, int accuracy, int powerPoints, bool makesContact)
            : base(name, type, power, accuracy, powerPoints, makesContact) { }

        public string DoHeal(Pokémon user)
        {
            string message = "{user.Name} used {this.Name}! ";
            message = user.Name + " used " + Name + "! ";
            if (Accuracy == 1) user.HealthPoints += Power;
            else message = user.Name + "'s heal missed!";
            return message;
        }
    }

    /// <summary>
    /// A Pokémon can alse receive damage from an item. The DamageItem determines whether this is the case.
    /// </summary>
    public class DamageItem : Item, IDagameable
    {
        /// <summary>
        /// The constructor for creating an instance of a DamageItem object.
        /// </summary>
        /// <param name="name">The name of the item.</param>
        /// <param name="power">The power of the item.</param>
        /// <param name="description">A description of the item.</param>
        /// <remarks>The DamageItem object doesn't have any extra properties over the Item object, it only adds a method and thus serves to distinguish between Healing and Damage items.</remarks>
        public DamageItem(string name, int power, string description)
            : base(name, power, description) { }

        /// <summary>
        /// A Pokémon can use an item on another Pokémon to inflict damage.
        /// </summary>
        /// <param name="user">The Pokémon using the item.</param>
        /// <param name="target">The Pokémon on which the item is used.</param>
        /// <returns>A description of what happened as a result of the used damage item.</returns>
        public string DoDamage(Pokémon user, Pokémon target)
        {
            string text = target.Name + " was damaged!";
            target.HealthPoints -= Power; // The value passed to the setter is equal to target.HealthPoints - this.Power. C# allows us to leave out "this." if there is no ambiguity between the parameters and properties, which should almost always be the case thanks to the naming convention of using capital for properties, underscore for fields and lowercase for properties. In JavaScript you're always required to write "this.".
            if (target.HealthPoints == 0) text += '\n' + target.Name + " Fainted!"; // We can use == 0 instead of <=0 here because the HealthPoints setter already makes sure it's never below 0;
            return text;
        }
    }


    public class HealingItem : Item, IHealable
    {
        public HealingItem(string name, int power, string description)
            : base(name, power, description) { }

        /// <summary>
        /// This function uses the item to heal a Pokémon.
        /// </summary>
        /// <param name="user">The Pokémon using the item.</param>
        public string DoHeal(Pokémon user)
        {
            string text = user.Name+" was healed!";
            user.HealthPoints += Power;
            return text;
            //throw new NotImplementedException();
        }
    }
}
