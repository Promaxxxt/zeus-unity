namespace Game2
{
	public class ItemOption
	{
		public int param;

		public long paramLong;

		public long getParamLong()
		{
			return (paramLong != 0L) ? paramLong : (long)param;
		}

		public sbyte active;

		public sbyte activeCard;

		public ItemOptionTemplate optionTemplate;

		public ItemOption()
		{
		}

		public ItemOption(int optionTemplateId, int param)
		{
			long p = (long)param;
			if (optionTemplateId == 22)
			{
				optionTemplateId = 6;
				p *= 1000L;
			}
			if (optionTemplateId == 23)
			{
				optionTemplateId = 7;
				p *= 1000L;
			}
			this.paramLong = p;
			this.param = (p > int.MaxValue) ? int.MaxValue : ((p < int.MinValue) ? int.MinValue : (int)p);
			optionTemplate = GameScr.gI().iOptionTemplates[optionTemplateId];
		}

		public string getOptionString()
		{
			long val = (paramLong != 0 || param == 0) ? paramLong : (long)param;
			return NinjaUtil.replace(optionTemplate.name, "#", NinjaUtil.getMoneys((double)val) + string.Empty);
		}

		public string getOptionName()
		{
			return NinjaUtil.replace(optionTemplate.name, "+#", string.Empty);
		}

		public string getOptiongColor()
		{
			return NinjaUtil.replace(optionTemplate.name, "$", string.Empty);
		}
	}
}
