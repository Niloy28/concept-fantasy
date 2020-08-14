namespace RPG2D
{
    [System.Serializable]
    public class Stats
    {
        public int level;
        public int hp;
        public int mp;
        public int attack;
        public int defense;
        public int magic;
        public int speed;
        public int luck;
        public int exp;

        public int Level => level;
        public int HP => hp;
        public int MP => mp;
        public int Attack => attack;
        public int Defense => defense;
        public int Magic => magic;
        public int Speed => speed;
        public int Luck => luck;
        public int EXP => exp;
    }
}