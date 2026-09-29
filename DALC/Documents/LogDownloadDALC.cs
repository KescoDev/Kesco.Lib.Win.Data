using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace Kesco.Lib.Win.Data.DALC.Documents
{
	public class LogDownloadDALC : DALC
	{
		private readonly static string docIDField = "КодДокумента";
		private readonly static string imageIDField = "КодИзображенияДокумента";
		private readonly static string compNameField = "СетевоеИмяКомпьютера";
		private readonly static string senderField = "КодСотрудника";
		private readonly static string saveTimeField = "ВремяСохранения";
		private readonly static string tableEmployeesName = "Инвентаризация.dbo.Сотрудники";
		private readonly static string employeeIDField = "КодСотрудника";

		public LogDownloadDALC(string connectionString) : base(connectionString)
		{
			//tableName = "Документы.dbo.logSaveDisk";
			tableName = "logSaveDisk";
			idField = "КодSaveDisk";
			nameField = "Путь";
			descriptionField = "ПричинаСохранения";
		}

		#region Accessors
		/// <summary>
		///  поле Сетевое Имя Компьютера
		/// </summary>
		public string CompNameField => compNameField;
		/// <summary>
		/// поле Кода Изображения Документа
		/// </summary>
		public string DocIDField => docIDField;
		public string ImageIDField => imageIDField;
		public string SaveTimeField => saveTimeField;
		public string SenderField => senderField;
		#endregion

		#region Change Data
		/// <summary>
		/// функция для записи одного значения в базу
		/// </summary>
		/// <param name="docImageID"></param>
		/// <param name="compName"></param>
		/// <param name="path"></param>
		/// <param name="reason"></param>
		/// <returns></returns>
		public int Log(int docID, int imageID, string compName, string path, string reason)
		{
			if (docID <= 0 || imageID <= 0)
			{
				return -1;
			}

			var query = 
				$"INSERT INTO {tableName} ({docIDField}, {imageIDField}, {compNameField}, {nameField}, {descriptionField}){Environment.NewLine}" +
				$"VALUES (@DocID, @ImageID, @CompName, @Path, @Reason){Environment.NewLine}" +
				$"SELECT SCOPE_IDENTITY() AS {idField}";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@DocID", SqlDbType.Int, docID);
				AddParam(cmd, "@ImageID", SqlDbType.Int, imageID);
				AddParam(cmd, "@CompName", SqlDbType.NVarChar, compName);
				AddParam(cmd, "@Path", SqlDbType.NVarChar, path);
				AddParam(cmd, "@Reason", SqlDbType.NVarChar, reason);
			}

			var i = GetField(query, idField, addParams);

			if (!(i is null))
			{
				return Convert.ToInt32(i);
			}

			return -1;
		}

		public bool Log(int[] docImageIDs, string compName, string path, string reason)
		{
			var queryBuilder = new StringBuilder();

			for (int i = 0; i < docImageIDs.Length; i++)
			{
				var t = 
					$"INSERT INTO {tableName}{System.Environment.NewLine}" +
					$"({imageIDField}, {compNameField}, {nameField}, {descriptionField}){Environment.NewLine}" +
					$"VALUES (@ImageID{i}, @CompName, @Path, @Reason) ";

				if (docImageIDs[i] > 0)
				{
					queryBuilder.AppendLine(t);
				}
			}

			if (queryBuilder.Length == 0)
			{
				return false;
			}

			var query = queryBuilder.ToString().TrimEnd(',');

			void addParams(SqlCommand cmd)
			{
				for (int i = 0; i < docImageIDs.Length; i++)
				{
					AddParam(cmd, $"@ImageID{i}", SqlDbType.Int, docImageIDs[i]);
				}

				AddParam(cmd, "@CompName", SqlDbType.NVarChar, compName);
				AddParam(cmd, "@Path", SqlDbType.NVarChar, path);
				AddParam(cmd, "@Reason", SqlDbType.NVarChar, reason);
			}

			return Exec(query, addParams);
		}

		public bool Update(int basicDocImageID, int insertDocImageID)
		{
			var query = 
				$" INSERT INTO {tableName} " +
				$"({imageIDField}, {compNameField}, {nameField}, {descriptionField}, {senderField}, {saveTimeField}){Environment.NewLine}" +
				$"SELECT @ImageID, {compNameField}, {nameField}, {descriptionField}, {senderField}, {saveTimeField}{Environment.NewLine}" +
				$"FROM {tableName}{Environment.NewLine}" +
				$"WHERE {imageIDField} = @BasicImageID";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@ImageID", SqlDbType.Int, insertDocImageID);
				AddParam(cmd, "@BasicImageID", SqlDbType.Int, basicDocImageID);
			}

			var res = Exec(query, addParams);

			return res;
		}

		/// <summary>
		/// Получение данных об выгрузке изображения на диск
		/// </summary>
		/// <param name="imageID">Код изображения документа</param>
		/// <returns>таблица с данными о выгрузках</returns>
		public DataTable GetLogForImage(int imageID)
		{
			var query = 
				$"SELECT {idField}, {nameField}, {descriptionField}, {saveTimeField}, ФИО, IOF, {compNameField}{Environment.NewLine}" +
				$"FROM {tableName} INNER JOIN {tableEmployeesName} AS ts ON {tableName}.{senderField} = ts.{employeeIDField}{Environment.NewLine}" +
				$"WHERE {imageIDField} = @ImageID{Environment.NewLine}" +
				$"ORDER BY {saveTimeField} DESC";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@ImageID", SqlDbType.Int, imageID);
			}

			var res = GetDataTable(query, addParams);

			return res;
		}
		#endregion
	}
}