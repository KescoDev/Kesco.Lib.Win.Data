using Kesco.Lib.Win.Data.DALC.Corporate;

using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace Kesco.Lib.Win.Data.DALC.Documents
{
	public class LogEmailDALC : DALC
	{
		private readonly static string docIDField = "КодДокумента";
		private readonly static string imageIDField = "КодИзображенияДокумента";
		private readonly static string senderEmployeeIdField = "КодСотрудника";
		private readonly static string senderNameField = "Отправитель";
		private readonly static string senderEmailField = "EmailОтправителя";
		private readonly static string recieverField = "Получатель";
		private readonly static string recieverPersonIDField = "КодЛицаПолучателя";
		private readonly static string recieverSubordinatePersonIDField = "КодЛицаПолучателяПодчинённого";
		private readonly static string sendTimeField = "ВремяОтправки";
		private readonly static string emailIDField = "ИдентификаторПисьма";
		private readonly static string conversationIDField = "ИдентификаторБеседы";
		private readonly static string emailTextField = "ТекстПисьма";

		private readonly static string tableEmployeesName = "Инвентаризация.dbo.Сотрудники";
		private readonly static string employeeIDField = EmployeeDALC.IdField0;// "КодСотрудника";

		public LogEmailDALC(string connectionString) : base(connectionString)
		{
			//tableName = "Документы.dbo.logEmail";
			tableName = "logEmail";
			idField = "КодEmail";
			nameField = "EmailПолучателя";
			descriptionField = "ТемаПисьма";
		}

		#region Accessors
		public string DocIDField => docIDField;
		public string ImageIDField => imageIDField;
		public string SenderEmployeeIdField => senderEmployeeIdField;
		public string SenderNameField => senderNameField;
		public string SenderEmailField => senderEmailField;
		public string RecieverField => recieverField;
		public string RecieverPersonIDField => recieverPersonIDField;
		public string RecieverSubordinatePersonIDField => recieverSubordinatePersonIDField;
		public string SendTimeField => sendTimeField;
		public string EmailIDField => emailIDField;
		public string ConversationIDField => conversationIDField;
		public string EmailTextField => emailTextField;
		#endregion

		#region Change Data
		public int LogEmail(
			int docID, int imageID, int senderEmployeeId, string senderName, string senderEmail, 
			string reciever, string email, int? recieverPersonID, int? recieverSubordinatePersonID,
			string emailTitle, string emailText)
		{
			if (imageID <= 0)
			{
				return -1;
			}

			var rpField = recieverPersonID is null ? string.Empty : $"{recieverPersonIDField}, ";
			var rpsField = recieverSubordinatePersonID is null ? string.Empty : $"{recieverSubordinatePersonIDField}, ";
			var rpParam = recieverPersonID is null ? string.Empty : "@RecieverPersonID, ";
			var rpsParam = recieverSubordinatePersonID is null ? string.Empty : "@RecieverSubordinatePersonID, ";

			var query =
				$"INSERT INTO {tableName} " +
				$"({docIDField}, {imageIDField}, {senderEmployeeIdField}, {senderNameField}, {senderEmailField}, " +
				$"{recieverField}, {nameField}, {rpField}{rpsField}" +
				$"{descriptionField}, {emailTextField}) " +
				$"VALUES (@DocID, @ImageID, @SenderEmployeeID, @SenderName, @SenderEmail, " +
				$"@Reciever, @Email, {rpParam}{rpsParam}@EmailTitle, @EmailText){System.Environment.NewLine}" +
				$"SELECT SCOPE_IDENTITY() AS {identityField}";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@DocID", SqlDbType.Int, docID);
				AddParam(cmd, "@ImageID", SqlDbType.Int, imageID);
				AddParam(cmd, "@SenderEmployeeID", SqlDbType.Int, senderEmployeeId);
				AddParam(cmd, "@SenderName", SqlDbType.NVarChar, senderName);
				AddParam(cmd, "@SenderEmail", SqlDbType.NVarChar, senderEmail);
				AddParam(cmd, "@Reciever", SqlDbType.NVarChar, reciever?? string.Empty);
				AddParam(cmd, "@Email", SqlDbType.VarChar, email);
				
				if (recieverPersonID is int)
				{
					AddParam(cmd, "@RecieverPersonID", SqlDbType.Int, recieverPersonID);
				}

				if (recieverSubordinatePersonID is int)
				{
					AddParam(cmd, "@RecieverSubordinatePersonID", SqlDbType.Int, recieverSubordinatePersonID);
				}

				AddParam(cmd, "@EmailTitle", SqlDbType.NVarChar, emailTitle);
				AddParam(cmd, "@EmailText", SqlDbType.NVarChar, emailText);
			}

			var res = GetIdentityField(query, addParams);

			return res;
		}

		/// <summary>
		/// обновление кода беседы у записи об отправки сообщения
		/// </summary>
		/// <param name="mailLodID">Код записи</param>
		/// <param name="conversationId">Код беседы</param>
		/// <returns><see langword="true"/> если запись обновлена</returns>
		public bool SetConversationIdAndEmailId(int mailLodID, string conversationId, string emailID)
		{
			var query =
				$"UPDATE {tableName} set {conversationIDField} = @ConversationId, {EmailIDField} = @EmailID{Environment.NewLine}" +
				$"WHERE {idField} = @mailLogID";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@MailLogID", SqlDbType.Int, mailLodID);
				AddParam(cmd, "@ConversationId", SqlDbType.VarChar, conversationId);
				AddParam(cmd, "@EmailID", SqlDbType.VarChar, emailID);
			}

			var res = Exec(query, addParams);

			return res;
		}

		#region old
		///// <summary>
		///// обновление кода беседы у записи об отправки сообщения
		///// </summary>
		///// <param name="mailLodID">Код записи</param>
		///// <param name="conversationId">Код беседы</param>
		///// <returns><see langword="true"/> если запись обновлена</returns>
		//public bool SetConversationId(int mailLodID, string conversationId)
		//{
		//	var query =
		//		$"UPDATE {tableName} set {conversationIDField}= @ConversationId{Environment.NewLine}" +
		//		$"WHERE {idField} = @mailLogID";

		//	void addParams(SqlCommand cmd)
		//	{
		//		AddParam(cmd, "@MailLogID", SqlDbType.Int, mailLodID);
		//		AddParam(cmd, "@ConversationId", SqlDbType.VarChar, conversationId);
		//	}

		//	var res = Exec(query, addParams);

		//	return res;
		//}

		/// <summary>
		/// обновление кода email у записи об отправки сообщения
		/// </summary>
		/// <param name="mailLodID">Код записи</param>
		/// <param name="conversationId">Код email</param>
		/// <returns><see langword="true"/> если запись обновлена</returns>
		//public bool SetEmailID(int mailLodID, string emailID)
		//{
		//	var query = 
		//		$"UPDATE {tableName} set {EmailIDField} = @EmailID{Environment.NewLine}" +
		//		$"WHERE {idField} = @mailLogID";

		//	void addParams(SqlCommand cmd)
		//	{
		//		AddParam(cmd, "@MailLogID", SqlDbType.Int, mailLodID);
		//		AddParam(cmd, "@EmailID", SqlDbType.VarChar, emailID);
		//	}

		//	var res = Exec(query, addParams);

		//	return res;
		//}
		#endregion

		public bool UpdateEmail(int basicDocImageID, int docID, int insertDocImageID)
		{
			var query =
				$" IF EXISTS (SELECT * FROM {tableName} WHERE {imageIDField} = @BasicImageID)" +
				$" INSERT INTO {tableName} " +
				$"({docIDField}, {imageIDField}, {recieverField}, {nameField}, {senderEmployeeIdField}, {sendTimeField}) " +
				$"SELECT @DocID, @ImageID, {recieverField}, {nameField}, {senderEmployeeIdField}, {sendTimeField} " +
				$"FROM {tableName} " +
				$"WHERE {imageIDField} = @BasicImageID";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@DocID", SqlDbType.Int, docID);
				AddParam(cmd, "@ImageID", SqlDbType.Int, insertDocImageID);
				AddParam(cmd, "@BasicImageID", SqlDbType.Int, basicDocImageID);
			}

			var res = Exec(query, addParams);

			return res;
		}
		#endregion

		/// <summary>
		/// Получение данных об отправке электронной почты
		/// </summary>
		/// <param name="imageID">Код изображения документа</param>
		/// <returns>таблица с данными об отправках электронной почты</returns>
		public DataTable GetLogForImage(int imageID)
		{
			var query =
				$"SELECT {idField}, {recieverField}, {tableName}.{nameField}, {emailIDField}, {conversationIDField}, " +
				$"{descriptionField}, {emailTextField}, {sendTimeField}, {tableName}.{senderEmployeeIdField}, " +
				$"ФИО, IOF{Environment.NewLine}" +
				$"FROM {tableName} INNER JOIN {tableEmployeesName} AS ts{Environment.NewLine}" +
				$"ON {tableName}.{senderEmployeeIdField} = ts.{employeeIDField}{Environment.NewLine}" +
				$"WHERE {tableName}.{imageIDField} = @ImageID{Environment.NewLine}" +
				$"ORDER BY {tableName}.{sendTimeField} DESC";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@ImageID", SqlDbType.Int, imageID);
			}

			var res = GetDataTable(query, addParams);

			return res;
		}

		public DataTable GetLogForImageAndEmploee(int imageID, int employeeID)
		{
			var query =
				$"SELECT {idField}, {recieverField}, {tableName}.{nameField}, {emailIDField}, {conversationIDField}, " +
				$"{descriptionField}, {emailTextField}, {sendTimeField}, {tableName}.{senderEmployeeIdField}, " +
				$"ФИО, IOF{Environment.NewLine}" +
				$"FROM {tableName} INNER JOIN {tableEmployeesName} AS ts ON{Environment.NewLine}" +
				$"{tableName}.{senderEmployeeIdField} = ts.{employeeIDField}{Environment.NewLine}" +
				$"WHERE {tableName}.{imageIDField} = @ImageID{Environment.NewLine}" +
				$"AND {tableName}.{senderEmployeeIdField} = {employeeID}{Environment.NewLine}" +
				$"ORDER BY {tableName}.{sendTimeField} DESC";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@ImageID", SqlDbType.Int, imageID);
			}

			var res = GetDataTable(query, addParams);

			return res;
		}

		public DataTable GetLogForEmailAndEmploee(string emailID, int employeeID)
		{
			var query =
				$"SELECT {idField}, {recieverField}, {tableName}.{nameField}, {emailIDField}, {conversationIDField}, " +
				$"{descriptionField}, {emailTextField}, {sendTimeField}, {tableName}.{senderEmployeeIdField}, " +
				$"ФИО, IOF{Environment.NewLine}" +
				$"FROM {tableName} INNER JOIN {tableEmployeesName} AS ts ON{Environment.NewLine}" +
				$"{tableName}.{senderEmployeeIdField} = ts.{employeeIDField}{Environment.NewLine}" +
				$"WHERE {tableName}.{emailIDField} = @ИдентификаторПисьма{Environment.NewLine}" +
				$"AND {tableName}.{senderEmployeeIdField} = {employeeID}" +
				$"ORDER BY {tableName}.{sendTimeField} DESC";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, $"@ИдентификаторПисьма", SqlDbType.VarChar, emailID);
			}

			var res = GetDataTable(query, addParams);

			return res;
		}
	}
}