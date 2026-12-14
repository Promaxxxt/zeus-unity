namespace Game3
{
	public class ItemTemplate
	{
		public short id;

		public sbyte type;

		public sbyte gender;

		public string name;

		public string[] subName;

		private string baseDescription;
        public string description {
            get { return (id>=2200 && id<=2209 || id>=2103 && id<=2107 || id>=2145 && id<=2155 || id==2210) ? NatsText.Get("item."+id,baseDescription) : baseDescription; }
            set { baseDescription=value; }
        }

		public sbyte level;

		public short iconID;

		public short part;

		public bool isUpToUp;

		public int w;

		public int h;

		public int strRequire;

		public ItemTemplate(short templateID, sbyte type, sbyte gender, string name, string description, sbyte level, int strRequire, short iconID, short part, bool isUpToUp)
		{
			id = templateID;
			this.type = type;
			this.gender = gender;
			this.name = name;
			this.name = Res.changeString(this.name);
			this.description = description;
			this.description = Res.changeString(baseDescription);
			this.level = level;
			this.strRequire = strRequire;
			this.iconID = iconID;
			this.part = part;
			this.isUpToUp = isUpToUp;
		}
	}
}