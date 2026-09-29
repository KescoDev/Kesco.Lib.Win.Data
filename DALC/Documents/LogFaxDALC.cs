using System;
using System.Data;
using System.Data.SqlClient;

namespace Kesco.Lib.Win.Data.DALC.Documents
{
	public class LogFaxDALC : DALC
	{
		private readonly static string docIDField = "КодДокумента";
		private readonly static string imageIDField = "КодИзображенияДокумента";
		private readonly static string sendTimeField = "ВремяОтправки";
		private readonly static string directionField = "Direction";
		private readonly static string employeeIDField = "КодСотрудника";
		private readonly static string senderField = "Отправитель";
		private readonly static string senderAddressField = "АдресОтправителя";
		private readonly static string recipientField = "Получатель";
		private readonly static string recipientAddressField = "АдресПолучателя";
		private readonly static string deliveryTypeField = "ТипОтправления";

		public LogFaxDALC(string connectionString) : base(connectionString)
		{
			//tableName = "Документы.dbo.vwИзображенияДокументовlog";
			tableName = "vwИзображенияДокументовlog";
			nameField = "Описание";
		}

		#region Accessors
		public string DocIDField => docIDField;
		public string ImageIDField => imageIDField;
		public string DirectionField => directionField;
		public string EmployeeIDField => employeeIDField;
		public string SenderField => senderField;
		public string SenderAddressField => senderAddressField;
		public string SendTimeField => sendTimeField;
		public string RecipientField => recipientField;
		public string RecipientAddressField => recipientAddressField;
		public string DeliveryTypeField => deliveryTypeField;
		#endregion

		/// <summary>
		/// Получение данных об отправке и получении факсов
		/// </summary>
		/// <param name="imageID">Код изображения документа</param>
		/// <returns>таблица с данными об отправках и получении факсов</returns>
		public DataTable GetLogForImage(int imageID)
		{
			var query =
				$"SELECT {docIDField}, {imageIDField}, {sendTimeField}, {directionField}, {employeeIDField}, {senderField}, {senderAddressField}, " +
				$"{recipientField}, {recipientAddressField}, {descriptionField}{Environment.NewLine}" +
				$"FROM {tableName}{Environment.NewLine}" +
				$"WHERE {deliveryTypeField} = 1 AND {imageIDField} = @ImageID{Environment.NewLine}" +
				$"ORDER BY {sendTimeField} DESC";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@ImageID", SqlDbType.Int, imageID);
			}

			var res = GetDataTable(query, addParams);

			return res;
		}
	}
}