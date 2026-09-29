using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Resources;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;
namespace Kesco.Lib.Win.Data.DALC.Documents.Search
{
	public static class Options
	{
		#region old
		//public Options(XmlDocument xml, string cnDocument, string cnPersons)
		//{

		//}

		//public void Add(string name)
		//{

		//}

		//public void Remove(string name)
		//{

		//}

		//private static string[] groupNames = new[] 
		//{
		//	"Документ",
		//	"Изображение",
		//	"Сообщения",
		//	"Эл. Форма",
		//	"Финоперации",
		//	"Связи",
		//	"1C",
		//	"Tab8",
		//	"Tab9",
		//	"Tab10"
		//};
		#endregion

		public const int maxGroupCount = 10;
		public const int maxOptionsInGroupCount = 30;

		private static ResourceManager resources;
		private static ResourceManager Resources => resources ?? (resources = new ResourceManager(typeof(Options)));

		public static int GetGroups(ref int[] IDs, ref string[] names)
		{
			//последовательно пробегаем все возможные опции и добавляем доступные группы
			int i = 0;

			IDs[i] = 0;
			names[i++] = Resources.GetString("Document");

			IDs[i] = 1;
			names[i++] = Resources.GetString("Image");

			IDs[i] = 2;
			names[i++] = Resources.GetString("EForm");

			IDs[i] = 3;
			names[i++] = Resources.GetString("Messages");

			IDs[i] = 4;
			names[i++] = Resources.GetString("Transactions");

			IDs[i] = 5;
			names[i++] = Resources.GetString("ImageSings");

			IDs[i] = 6;
			names[i++] = Resources.GetString("Links");

			IDs[i] = 7;
			names[i++] = Resources.GetString("Buh");

			return i;
		}

		public static int GetOptionsInGroup(int groupID, ref OptionAttribute[] metas)
		{
			//последовательно пробегаем все возможные опции и добавляем доступные
			int i = 0;

			switch (groupID)
			{
				case 0:
					metas[i++] = Option.GetMeta(typeof(Document.КодДокумента));
					metas[i++] = Option.GetMeta(typeof(Document.СтрокаПоиска));
					metas[i++] = Option.GetMeta(typeof(Document.ЛицаКонтрагенты));
					metas[i++] = Option.GetMeta(typeof(Document.ТипДокумента));
					metas[i++] = Option.GetMeta(typeof(Document.Название));
					metas[i++] = Option.GetMeta(typeof(Document.Номер));
					metas[i++] = Option.GetMeta(typeof(Document.Дата));
					metas[i++] = Option.GetMeta(typeof(Document.Описание));
					metas[i++] = Option.GetMeta(typeof(Document.ВРаботе));
					metas[i++] = Option.GetMeta(typeof(Document.ChangedBy));
					break;

				case 1:
					metas[i++] = Option.GetMeta(typeof(Image.Изображение));
					metas[i++] = Option.GetMeta(typeof(Image.ИзображениеОтсутствует));

					metas[i++] = Option.GetMeta(typeof(Image.Сохранил));
					metas[i++] = Option.GetMeta(typeof(Image.ДатаАрхивирования));

					metas[i++] = Option.GetMeta(typeof(Image.ChangedBy));
					metas[i++] = Option.GetMeta(typeof(Image.ДатаИзменения));

					metas[i++] = Option.GetMeta(typeof(Image.Хранилище));
					metas[i++] = Option.GetMeta(typeof(Image.НеВХранилище));

					metas[i++] = Option.GetMeta(typeof(Image.Email.СубъектОтправкиЭлПочты));
					metas[i++] = Option.GetMeta(typeof(Image.NotEmail.СубъектНеОтправкиЭлПочты));
					metas[i++] = Option.GetMeta(typeof(Image.NotEmail.ДатаНеОтправкиЭлПочты));

					metas[i++] = Option.GetMeta(typeof(Image.Fax.СубъектОтправкиФакса));
					metas[i++] = Option.GetMeta(typeof(Image.NotFax.СубъектНеОтправкиФакса));
					metas[i++] = Option.GetMeta(typeof(Image.NotFax.ДатаНеОтправкиФакса));

					metas[i++] = Option.GetMeta(typeof(Image.Download.СубъектВыгрузкиВфайл));
					metas[i++] = Option.GetMeta(typeof(Image.NotDownload.СубъектНеВыгрузкиВфайл));
					metas[i++] = Option.GetMeta(typeof(Image.NotDownload.ДатаНеВыгрузкиВфайл));
					
					metas[i++] = Option.GetMeta(typeof(Image.Print.СубъектОтправкиНаПринтер));
					metas[i++] = Option.GetMeta(typeof(Image.NotPrint.СубъектНеОтправкиНаПринтер));
					metas[i++] = Option.GetMeta(typeof(Image.NotPrint.ДатаНеОтправкиНаПринтер));

					metas[i++] = Option.GetMeta(typeof(Image.Получено));//по факсу
					
					metas[i++] = Option.GetMeta(typeof(Image.РазмерИзображения));
					metas[i++] = Option.GetMeta(typeof(Image.КоличествоСтраниц));
					metas[i++] = Option.GetMeta(typeof(Image.ТипФайлаИзображения));
					break;

				case 5:
					metas[i++] = Option.GetMeta(typeof(Image.Sign.Подписан));
					metas[i++] = Option.GetMeta(typeof(Image.Sign.ПодписанМной));
					metas[i++] = Option.GetMeta(typeof(Image.Sign.ДатаПодписания));
					metas[i++] = Option.GetMeta(typeof(Image.NoSign.НеПодписан));
					metas[i++] = Option.GetMeta(typeof(Image.NoSign.НеПодписанМной));
					metas[i++] = Option.GetMeta(typeof(Image.Sign.Аннулировано));
					metas[i++] = Option.GetMeta(typeof(Image.Sign.ДатаАннулирования));
					metas[i++] = Option.GetMeta(typeof(Image.NoSign.НеАннулирован));
					metas[i++] = Option.GetMeta(typeof(Image.Sign.ИмеетШтампы));
					metas[i++] = Option.GetMeta(typeof(Image.NoSign.НеИмеетШтампов));
					metas[i++] = Option.GetMeta(typeof(Image.Sign.УстановленДСП));
					metas[i++] = Option.GetMeta(typeof(Image.NoSign.НеДСП));
					break;

				case 2:
					metas[i++] = Option.GetMeta(typeof(EForm.ЭлФорма));
					metas[i++] = Option.GetMeta(typeof(EForm.ЭлФормаОтсутствует));
					metas[i++] = Option.GetMeta(typeof(EForm.СуммаДокумента));
					metas[i++] = Option.GetMeta(typeof(EForm.ChangedBy));
					metas[i++] = Option.GetMeta(typeof(EForm.ChangedByMe));
					metas[i++] = Option.GetMeta(typeof(EForm.ПечатнаяФорма));
					metas[i++] = Option.GetMeta(typeof(EForm.ОтсутствуетПечатнаяФорма));
					metas[i++] = Option.GetMeta(typeof(Contract.LinkedToByCurator));
					metas[i++] = Option.GetMeta(typeof(Contract.LinkedToByCuratorMe));
					metas[i++] = Option.GetMeta(typeof(EForm.ДатаОплаты));
					metas[i++] = Option.GetMeta(typeof(EForm.Sign.Выполнен));
					metas[i++] = Option.GetMeta(typeof(EForm.Sign.ДатаВыполнения));
					metas[i++] = Option.GetMeta(typeof(EForm.NoSign.НеВыполнен));
					metas[i++] = Option.GetMeta(typeof(EForm.Sign.Подписан));
					metas[i++] = Option.GetMeta(typeof(EForm.Sign.ПодписанМной));
					metas[i++] = Option.GetMeta(typeof(EForm.Sign.ДатаПодписания));
					metas[i++] = Option.GetMeta(typeof(EForm.NoSign.НеПодписан));
					metas[i++] = Option.GetMeta(typeof(EForm.NoSign.НеПодписанМной));
					break;

				case 3:
					metas[i++] = Option.GetMeta(typeof(Message.Incoming.Incoming_By));
					metas[i++] = Option.GetMeta(typeof(Message.Incoming.Incoming_Read));
					metas[i++] = Option.GetMeta(typeof(Message.Incoming.Incoming_Unread));
					metas[i++] = Option.GetMeta(typeof(Message.Incoming.Incoming_Date));
					metas[i++] = Option.GetMeta(typeof(Message.Incoming.Incoming_Text));
					metas[i++] = Option.GetMeta(typeof(Message.Outgoing.Outgoing_By));
					metas[i++] = Option.GetMeta(typeof(Message.Outgoing.Outgoing_Date));
					metas[i++] = Option.GetMeta(typeof(Message.Outgoing.Outgoing_Text));
					metas[i++] = Option.GetMeta(typeof(Message.FromTo));
					break;

				case 4:
					metas[i++] = Option.GetMeta(typeof(Transaction.Финоперации));
					metas[i++] = Option.GetMeta(typeof(Transaction.ФиноперацииОтсутствуют));
					metas[i++] = Option.GetMeta(typeof(Transaction.ДатаФиноперации));
					metas[i++] = Option.GetMeta(typeof(Transaction.ТипФиноперации));
					metas[i++] = Option.GetMeta(typeof(Transaction.ФиноперацияОснование));
					metas[i++] = Option.GetMeta(typeof(Transaction.ФиноперацияПодтверждение));
					break;

				case 6:
					metas[i++] = Option.GetMeta(typeof(Links.СвязанСДокументом));
					metas[i++] = Option.GetMeta(typeof(Links.ТипОснования));
					metas[i++] = Option.GetMeta(typeof(Links.НетТипаОснования));
					metas[i++] = Option.GetMeta(typeof(Links.ТипВытекающего));
					metas[i++] = Option.GetMeta(typeof(Links.НетТипаВытекающего));
					break;

				case 7:
					metas[i++] = Option.GetMeta(typeof(_1C.Проведен));
					metas[i++] = Option.GetMeta(typeof(_1C.НеПроведен));
					metas[i++] = Option.GetMeta(typeof(_1C.Бухгалтерский));
					break;
			}

			return i;
		}

		public static void FlatternDocument(XmlDocument doc)
		{
			if (doc.DocumentElement is null)
				return;

			XmlElement elIncoming = doc.CreateElement("Option");
			elIncoming.SetAttribute("name", "Message.Incoming");

			XmlElement elOutgoing = doc.CreateElement("Option");
			elOutgoing.SetAttribute("name", "Message.Outgoing");

			XmlElement elImage = doc.CreateElement("Option");
			elImage.SetAttribute("name", "Image.Image");

			XmlElement elSend = doc.CreateElement("Option");
			elSend.SetAttribute("name", "Image.Send");

			XmlElement elNotSend = doc.CreateElement("Option");
			elNotSend.SetAttribute("name", "Image.NotSend");

			XmlElement elEmail = doc.CreateElement("Option");
			elEmail.SetAttribute("name", "Image.Email");

			XmlElement elNotEmail = doc.CreateElement("Option");
			elNotEmail.SetAttribute("name", "Image.NotEmail");

			XmlElement elFax = doc.CreateElement("Option");
			elFax.SetAttribute("name", "Image.Fax");

			XmlElement elNotFax = doc.CreateElement("Option");
			elNotFax.SetAttribute("name", "Image.NotFax");

			XmlElement elDownload = doc.CreateElement("Option");
			elDownload.SetAttribute("name", "Image.Download");

			XmlElement elNotDownload = doc.CreateElement("Option");
			elNotDownload.SetAttribute("name", "Image.NotDownload");

			XmlElement elPrint = doc.CreateElement("Option");
			elPrint.SetAttribute("name", "Image.Print");

			XmlElement elNotPrint = doc.CreateElement("Option");
			elNotPrint.SetAttribute("name", "Image.NotPrint");

			XmlElement elSignEform = doc.CreateElement("Option");
			elSignEform.SetAttribute("name", "EForm.Sing");

			XmlElement elSignImage = doc.CreateElement("Option");
			elSignImage.SetAttribute("name", "Image.Sign");

			XmlElement elNoSignImage = doc.CreateElement("Option");
			elNoSignImage.SetAttribute("name", "Image.NoSign");

			//XmlElement elNoSignEform = doc.CreateElement("Option");
			//elNoSignEform.SetAttribute("name", "ЭлФорма");

			XmlNodeList list;

			list = doc.SelectNodes("Options/Option[@name='Message.Incoming']");
			
			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);
			
			list = doc.SelectNodes("Options/Option[@name='Message.Outgoing']");
			
			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);
			
			list = doc.SelectNodes("Options/Option[@name='Image.Image']");
			
			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);

			list = doc.SelectNodes("Options/Option[@name='Image.Send']");

			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);

			list = doc.SelectNodes("Options/Option[@name='Image.NotSend']");

			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);

			list = doc.SelectNodes("Options/Option[@name='Image.Email']");

			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);

			list = doc.SelectNodes("Options/Option[@name='Image.NotEmail']");

			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);

			list = doc.SelectNodes("Options/Option[@name='Image.Fax']");

			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);

			list = doc.SelectNodes("Options/Option[@name='Image.NotFax']");

			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);

			list = doc.SelectNodes("Options/Option[@name='Image.Download']");

			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);

			list = doc.SelectNodes("Options/Option[@name='Image.NotDownload']");

			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);

			list = doc.SelectNodes("Options/Option[@name='Image.Print']");

			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);

			list = doc.SelectNodes("Options/Option[@name='Image.NotPrint']");

			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);

			list = doc.SelectNodes("Options/Option[@name='EForm.Sing']");
			
			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);
			
			list = doc.SelectNodes("Options/Option[@name='Image.Sign']");
			
			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);
			
			list = doc.SelectNodes("Options/Option[@name='Image.NoSign']");
			
			foreach (XmlElement elOption in list)
				doc.DocumentElement.RemoveChild(elOption);
			
			list = doc.SelectNodes("Options/Option");
			
			foreach (XmlElement elOption in list)
			{
				switch (elOption.GetAttribute("name"))
				{
					case "Message.Incoming.By":
					case "Message.Incoming.Read":
					case "Message.Incoming.Unread":
					case "Message.Incoming.Date":
					case "Message.Incoming.Text":
					case "Message.Incoming.Chief":
					case "Message.Incoming.Employee":
						elIncoming.SetAttribute("enabled", "true");
						break;

					case "Message.Outgoing.By":
					case "Message.Outgoing.Date":
					case "Message.Outgoing.Text":
						elOutgoing.SetAttribute("enabled", "true");
						break;

					case "Image.Хранилище":
					case "Image.НеВХранилище":
					case "Image.Изображение":
					case "Image.ДатаАрхивирования":
					case "Image.ChangedBy":
					case "Image.Сохранил":
					case "Image.ДатаИзменения":
					case "Image.ИзменилХранилище":
					case "Image.ИзмененоХранилище":
					case "Image.РазмерИзображения":
					case "Image.КоличествоСтраниц":
					case "Image.ТипФайлаИзображения":
						elImage.SetAttribute("enabled", "true");
						break;

					case "Image.ТипОтправки":
					case "Image.ДатаОтправки":
					case "Image.Отправитель":
						elSend.SetAttribute("enabled", "true");
						break;

					case "Image.ДатаНеОтправлялось":
					case "Image.НеОтправлялось":
						elNotSend.SetAttribute("enabled", "true");
						break;

					case "Image.ДатаОтправкиЭлПочты":
					case "Image.СубъектОтправкиЭлПочты":
					case "Image.АдресЭлПочты":
						elEmail.SetAttribute("enabled", "true");
						break;

					case "Image.ДатаНеОтправкиЭлПочты":
					case "Image.СубъектНеОтправкиЭлПочты":
						elNotEmail.SetAttribute("enabled", "true");
						break;

					case "Image.ДатаОтправкиФакса":
					case "Image.СубъектОтправкиФакса":
						elFax.SetAttribute("enabled", "true");
						break;

					case "Image.ДатаНеОтправкиФакса":
					case "Image.СубъектНеОтправкиФакса":
						elNotFax.SetAttribute("enabled", "true");
						break;

					case "Image.ДатаВыгрузкиВфайл":
					case "Image.СубъектВыгрузкиВфайл":
						elDownload.SetAttribute("enabled", "true");
						break;

					case "Image.ДатаНеВыгрузкиВфайл":
					case "Image.СубъектНеВыгрузкиВфайл":
						elNotDownload.SetAttribute("enabled", "true");
						break;

					case "Image.ДатаОтправкиНаПринтер":
					case "Image.СубъектОтправкиНаПринтер":
						elPrint.SetAttribute("enabled", "true");
						break;

					case "Image.ДатаНеОтправкиНаПринтер":
					case "Image.СубъектНеОтправкиНаПринтер":
						elNotPrint.SetAttribute("enabled", "true");
						break;

					case "EForm.Sing.Выполнен":
					case "EForm.Sing.ДатаВыполнения":
						elSignEform.SetAttribute("enabled", "true");
						break;

					case "Image.Sing.Аннулировано":
					case "Image.Sing.ДатаАннулирования":
						elSignImage.SetAttribute("enabled", "true");
						break;

					case "Image.NoSing.НеПодписан":
					case "Image.NoSing.НеАннулирован":
					case "Image.NoSing.НеИмеетШтампов":
					case "Image.NoSing.НеПодписанМной":
						elNoSignImage.SetAttribute("enabled", "true");
						break;

					//case "EForm.NoSing.НеПодписан":
					//case "EForm.NoSing.НеВыполнен":
					//case "EForm.NoSing.НеПодписанМной":
					//	elNoSignEform.SetAttribute("enabled", "true");
					//	break;
				}
			}

			if (elOutgoing.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elOutgoing);
			
			if (elIncoming.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elIncoming);
			
			if (elImage.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elImage);
			
			if (elSend.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elSend);

			if (elNotSend.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elNotSend);

			if (elEmail.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elEmail);

			if (elNotEmail.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elNotEmail);

			if (elFax.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elFax);

			if (elNotFax.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elNotFax);

			if (elDownload.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elDownload);

			if (elNotDownload.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elNotDownload);

			if (elPrint.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elPrint);

			if (elNotPrint.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elNotPrint);

			if (elSignEform.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elSignEform);
			
			if (elSignImage.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elSignImage);
			
			if (elNoSignImage.Attributes.Count > 1)
				doc.DocumentElement.AppendChild(elNoSignImage);

			//if(elNoSignEform.Attributes.Count > 1 && doc.SelectNodes("Options/Option[@name='ЭлФорма']").Count == 0)
			//	doc.DocumentElement.AppendChild(elNoSignEform);
		}

		public static string SelectFrom = "SELECT * FROM Документы.dbo.vwДокументы as T0 WITH(NOLOCK)";

		public static string GetSQL(XmlDocument doc)
		{
			string ret = string.Empty;
			string opt;
			FlatternDocument(doc);

			XmlNodeList list = doc.SelectNodes("Options/Option");
			Option option;

			foreach (XmlElement elOption in list)
			{
				if (elOption.GetAttribute("name") == "находится в Работе")
					elOption.SetAttribute("name", "ВРаботе");
				else if (elOption.GetAttribute("name") == "Image.ИзображениеОтсутствует")
					elOption.SetAttribute("name", "ИзображениеОтсутствует");
				else if (elOption.GetAttribute("name") == "EForm.NoSing" || elOption.GetAttribute("name") == "EForm.NoSign")
					continue;

				option = Option.CreateOption(elOption);
				opt = option.GetSQL(false);

				if (opt is null)
					continue;
				
				ret += "\n" + (ret.Length == 0 ? "WHERE" : "AND") + " (" + opt + ")";
			}

			ret = SelectFrom + "\n" + ret;

			return ret;
		}

		public static string GetSQL(string xml)
		{
			var doc = new XmlDocument();
			doc.LoadXml(xml);

			return GetSQL(doc);
		}

		public static bool HasOption(XmlDocument doc, Type optionType)
		{
			OptionAttribute atr = Option.GetMeta(optionType);

			XmlNodeList list = doc.SelectNodes("Options/Option[@name='" + atr.Name + "']");
			
			if (list == null || (list.Count < 1 && atr.Name.Equals("ВРаботе")))
				list = doc.SelectNodes("Options/Option[@name='находится в Работе']");

			return list != null && list.Count > 0;
		}

		public static bool HasOption(string xml, Type optionType)
		{
			var doc = new XmlDocument();
			doc.LoadXml(xml);
			
			return HasOption(doc, optionType);
		}

		public static string GetHTML(XmlDocument doc)
		{
			var sb = new StringBuilder();

			XmlNodeList list = doc.SelectNodes("Options/Option");
			Option option;

			foreach (XmlElement elOption in list)
			{
				option = Option.CreateOption(elOption);
				if (option.GetHTML().Length == 0 || option.IsSubOption())
					continue;
				if (sb.Length != 0)
					sb.Append(" " + Resources.GetString("And") + " ");
				sb.Append(option.GetHTML());
				var suboptions = option.GetSubOptions();
				if (suboptions != null && suboptions.Count > 0)
				{
					Option subOption;
					SortedList<int, Option> sOptions = new SortedList<int, Option>();
					foreach (string str in suboptions)
					{
						XmlElement subxml = (XmlElement)doc.SelectSingleNode("Options/Option[@name='" + str + "']");
						if (subxml != null)
							subOption = Option.CreateOption(subxml);
						else
						{
							var elOptions = (XmlElement)doc.SelectSingleNode("Options");
							if (elOptions != null)
							{
								subxml = doc.CreateElement("Option");
								subxml.SetAttribute("name", str);
								elOptions.AppendChild(elOption);
							}
						}
						subOption = Option.CreateOption(subxml);
						sOptions.Add(subOption.Meta.Index, subOption);
					}
					for (int k = 1; k <= sOptions.Count; k++)
					{
						sb.Append(" ");
						sb.Append(sOptions[k].GetHTML());
					}
				}
				sb.Append("<br>\n");
			}

			return sb.ToString();
		}

		public static string GetHTML(string xml)
		{
			var doc = new XmlDocument();
			doc.LoadXml(xml);

			return GetHTML(doc);
		}

		public static string GetText(XmlDocument doc)
		{
			var sb = new StringBuilder();
			FlatternDocument(doc);
			XmlNodeList list = doc.SelectNodes("Options/Option");
			Option option;
			string s;

			foreach (XmlElement elOption in list)
			{
				if (elOption.GetAttribute("name") == "находится в Работе")
					elOption.SetAttribute("name", "ВРаботе");
				else if (elOption.GetAttribute("name") == "Image.ИзображениеОтсутствует")
					elOption.SetAttribute("name", "ИзображениеОтсутствует");
				else if (elOption.GetAttribute("name") == "EForm.NoSing" || elOption.GetAttribute("name") == "EForm.NoSign")
					continue;
				option = Option.CreateOption(elOption);
				s = option.GetText();
				if (s.Length == 0 || s == ".")
					continue;

				if (sb.Length != 0)
					sb.Append("\n " + Resources.GetString("And") + " ");
				sb.Append(s);
			}

			return sb.ToString();
		}

		public static string GetText(string xml)
		{
			var doc = new XmlDocument();
			doc.LoadXml(xml);

			return GetText(doc);
		}

		public static string GetShortText(XmlDocument doc)
		{
			var sb = new StringBuilder();
			FlatternDocument(doc);
			XmlNodeList list = doc.SelectNodes("Options/Option");
			Option option;
			string s;

			foreach (XmlElement elOption in list)
			{
				if (elOption.GetAttribute("name") == "находится в Работе")
					elOption.SetAttribute("name", "ВРаботе");
				else if (elOption.GetAttribute("name") == "Image.ИзображениеОтсутствует")
					elOption.SetAttribute("name", "ИзображениеОтсутствует");
				else if (elOption.GetAttribute("name") == "EForm.NoSing" || elOption.GetAttribute("name") == "EForm.NoSign")
					continue;
				option = Option.CreateOption(elOption);

				s = option.GetShortText();
				if (s.Length == 0)
					continue;
				if (sb.Length != 0)
					sb.Append(";");
				sb.Append(s);
			}

			return sb.ToString();
		}

		public static string GetShortText(string xml)
		{
			var doc = new XmlDocument();
			doc.LoadXml(xml);

			return GetShortText(doc);
		}

		public static XmlElement GetSearchElementFormQueryString(string query)
		{
			var xml = new XmlDocument();
			XmlElement elSearch = xml.CreateElement("search");

			string key;
			string val;
			string[] pair;

			if (query != null)
				foreach (string x in query.Split('&'))
				{
					pair = x.Split('=');
					if (pair.Length != 2)
						continue;
					key = HttpUtility.UrlDecode(pair[0]);
					val = HttpUtility.UrlDecode(pair[1]).Trim();
					if (val.Equals(""))
						continue;

					elSearch.SetAttribute(key, val);
				}

			return elSearch;
		}

		public static string GetXMLFromSearchElement(XmlElement elSearch)
		{
			bool isA;
			string val;
			string[] arr;

			XmlDocument xml = GetXmlDocument(elSearch.GetAttribute("options"));
			XmlElement elOption;

			Match m;

			foreach (XmlAttribute a in elSearch.Attributes)
			{
				if ((m = Regex.Match(a.Name, "^выполнен$", RegexOptions.IgnoreCase)).Success)
				// Добавил ВОВАН// Вован сволоч
				{
					elOption = GetElOption(xml, "Выполнен");
				}

				if ((m = Regex.Match(a.Name, "^title$", RegexOptions.IgnoreCase)).Success)
				{
					xml.DocumentElement.SetAttribute("title", elSearch.GetAttribute(m.Groups[0].Value));
				}

				if ((m = Regex.Match(a.Name, "^search$", RegexOptions.IgnoreCase)).Success)
				{
					elOption = GetElOption(xml, "СтрокаПоиска");
					elOption.SetAttribute("value", elSearch.GetAttribute(m.Groups[0].Value));
				}

				if ((m = Regex.Match(a.Name, "^([_]{0,1})types$", RegexOptions.IgnoreCase)).Success)
				{
					arr = elSearch.GetAttribute(m.Groups[0].Value).Replace('a', 'A').Split('A');
					val = arr[0];
					isA = arr.Length > 1;

					elOption = GetElOption(xml, "ТипДокумента");
					elOption.SetAttribute("value", Document.ТипДокумента.NormalizeS(val));
					elOption.SetAttribute("fixed", m.Groups[1].Value.Length == 0 ? "true" : "false");
				}

				if ((m = Regex.Match(a.Name, "^([_]{0,1})persons$", RegexOptions.IgnoreCase)).Success)
				{
					arr = elSearch.GetAttribute(m.Groups[0].Value).Replace('a', 'A').Split('A');
					val = arr[0];
					isA = arr.Length > 1;

					elOption = GetElOption(xml, "ЛицаКонтрагенты");
					elOption.SetAttribute("value", val);
					elOption.SetAttribute("mode", isA ? "and" : "or");
					elOption.SetAttribute("fixed", m.Groups[1].Value.Length == 0 ? "true" : "false");
				}

				if ((m = Regex.Match(a.Name, "^([_]{0,1})date$", RegexOptions.IgnoreCase)).Success)
				{
					isA = m.Groups[1].Value.Length == 0;
					val = elSearch.GetAttribute(m.Groups[0].Value);
					m = Regex.Match(val, "^[_]{0,1}(\\d{8})([M]{0,1})([B]{0,1})$", RegexOptions.IgnoreCase);

					if (m.Success)
					{
						DateTime date = DateTime.ParseExact(m.Groups[1].Value, "yyyyMMdd", CultureInfo.InvariantCulture);
						elOption = GetElOption(xml, "Дата");

						if (m.Groups[2].Value.Length > 0)
							elOption.SetAttribute("min", date.ToString("dd.MM.yyyy"));
						else
						{
							elOption.SetAttribute("max", date.ToString("dd.MM.yyyy"));
							if (m.Groups[3].Value.Length == 0)
								elOption.SetAttribute("min", date.ToString("dd.MM.yyyy"));
						}

						elOption.SetAttribute("fixed", isA ? "true" : "false");
					}
				}
			}

			return xml.OuterXml;
		}

		private static XmlElement GetElOption(XmlDocument xml, string name)
		{
			XmlElement elOption = (XmlElement)xml.SelectSingleNode("Options/Option[@name=\"" + name + "\"]");

			if (elOption == null)
			{
				elOption = xml.CreateElement("Option");
				elOption.SetAttribute("name", name);
				xml.DocumentElement.AppendChild(elOption);
			}

			return elOption;
		}

		private static XmlDocument GetXmlDocument(string xml)
		{
			var doc = new XmlDocument();

			try
			{
				doc.LoadXml(xml);
				if (doc.SelectSingleNode("Options") == null)
					throw new Exception("1");
			}
			catch
			{
				if (doc.DocumentElement != null)
					doc.RemoveChild(doc.DocumentElement);
				doc.AppendChild(doc.CreateElement("Options"));
			}

			return doc;
		}

		public static string PrepareTextParameter(string text)
		{
			string ret = text;
			using (var cm = new SqlCommand())
			using (cm.Connection = new SqlConnection(Settings.DS_document))
			{
				cm.CommandText = "SELECT Инвентаризация.dbo.fn_SplitWords(Инвентаризация.dbo.fn_ReplaceKeySymbols(@text))";
				cm.Parameters.AddWithValue("@text", text);

				try
				{
					cm.Connection.Open();
					ret = (string)cm.ExecuteScalar();
				}
				catch (SqlException sex)
				{
					Env.WriteSqlToLog(sex, cm);
				}
				catch (Exception ex)
				{
					Env.WriteToLog(ex);
				}
				finally
				{
					cm.Connection.Close();
				}
			}

			return ret;
		}
	}
}