using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Image.NoSign
{
	[Option("Image.NoSign.НеДСП", typeof(НеДСП))]
	public class НеДСП : SearchOption
	{
		protected НеДСП(XmlElement el) : base(el)
		{
			NegativeOption = new string[] { "Image.Sing.УстановленДСП", "ИзображениеОтсутствует" };
		}

		public override bool OpenWindow()
		{
			return false;
		}

		//public override string GetHTML()
		//{
		//	return string.Empty;
		//}

		public override string GetSQL(bool throwOnError)
		{
			try
			{
					return @"
  EXISTS ( SELECT * FROM vwИзображенияДокументов TI WHERE TI.КодДокумента = T0.КодДокумента 
  AND  КодИзображенияДокумента NOT IN (SELECT КодИзображенияДокумента FROM ПодписиДокументов L WHERE L.КодДокумента = T0.КодДокумента AND ТипПодписи = 101))";
			}
			catch(Exception ex)
			{
				if(throwOnError)
					throw ex;
				return null;
			}
		}
	}
}
