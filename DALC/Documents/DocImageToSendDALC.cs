using System;
using System.Data;
using System.Data.SqlClient;

namespace Kesco.Lib.Win.Data.Documents
{
	/// <summary>
	/// Доступ к таблице сохранения параметров отправки изображений из Архива
	/// </summary>
	public class DocImageToSendDALC : DALC.DALC
	{
		private static readonly string imageIDField = "КодИзображенияДокумента";
		private static readonly string folderIDField = "КодПапкиДокументов";
		private static readonly string empIDField = "КодСотрудника";
		private static readonly string sendTypeField = "ТипОтправки"; //0 - none, 1 - email, 2 - send, 3 - all
		private static readonly string pagesTypeField = "ТипВыбораСтраниц";
		private static readonly string pagesField = "Страницы";
		private static readonly string formatTypeField = "ТипКонвертации";
		private static readonly string colorTypeField = "ТипЦвета";
		private static readonly string notesField = "Заметки";
		private static readonly string stampsField = "Штампы";
		private static readonly string fileNameField = "НазваниеФайла";

		public DocImageToSendDALC(string connectionString) : base(connectionString)
		{
			tableName = "vwИзображенияДокументовНаОтправкуВПапках";
			idField = "";
			nameField = "";
		}

		#region Public properties
		public static string ImageIDField => imageIDField;
		public static string FolderIDField => folderIDField;
		public static string EmpIDField => empIDField;
		public static string SendTypeField => sendTypeField;
		public static string PagesTypeField => pagesTypeField;
		public static string PagesField => pagesField;
		public static string FormatTypeField => formatTypeField;
		public static string ColorTypeField => colorTypeField;
		public static string NotesField => notesField;
		public static string StampsField => stampsField;
		public static string FileNameField => fileNameField;
		#endregion

		#region Get Data
		/// <summary>
		/// Получение параметров отправки изображений, привязанных к рабочей папке
		/// </summary>
		/// <param name="folderID">Код рабочей папки</param>
		/// <param name="empID">Код сотрудника</param>
		/// <returns>Возвращает DataTable с данными о изображениях документа с параметрами отправки, привязанных к рабочей папке</returns>
		public DataTable GetDocImagesToSend(int folderID, int empID)
		{
			var query =
				$"SELECT {imageIDField}, {folderIDField}, {empIDField}, {sendTypeField}, {pagesTypeField}, {pagesField}, {formatTypeField}, " +
				$"{colorTypeField}, {notesField}, {stampsField}, {fileNameField}, {editorField}, {editedField}{Environment.NewLine}" +
				$"FROM {tableName}{Environment.NewLine}" +
				$"WHERE {folderIDField} = @FolderID AND {empIDField} = @EmpID";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@FolderID", SqlDbType.Int, folderID);
				AddParam(cmd, "@EmpID", SqlDbType.Int, empID);
			}

			var res = GetDataTable(query, addParams);

			return res;
		}

		/// <summary>
		/// Получение параметров отправки изображений, привязанных к рабочей папке
		/// </summary>
		/// <param name="folderID">Код рабочей папки</param>
		/// <param name="empID">Код сотрудника</param>
		/// <param name="sendType">Тип отправки</param>
		/// <returns>Возвращает DataTable с данными о изображениях документа с параметрами отправки, привязанных к рабочей папке</returns>
		public DataTable GetDocImagesToSend(int folderID, int empID, int sendType)
		{
			var query =
				$"SELECT {imageIDField}, {folderIDField}, {empIDField}, {sendTypeField}, {pagesTypeField}, {pagesField}, {formatTypeField}, " +
				$"{colorTypeField}, {notesField}, {stampsField}, {fileNameField}, {editorField}, {editedField}{Environment.NewLine}" +
				$"FROM {tableName}{Environment.NewLine}" +
				$"WHERE {folderIDField} = @FolderID AND {empIDField} = @EmpID AND {sendTypeField} = @sendType";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@FolderID", SqlDbType.Int, folderID);
				AddParam(cmd, "@EmpID", SqlDbType.Int, empID);
				AddParam(cmd, "@sendType", SqlDbType.TinyInt, sendType);
			}

			var res = GetDataTable(query, addParams);

			return res;
		}
		#endregion

		#region Change Data
		/// <summary>
		/// Вызов процедуры добавления параметров изображения для отправки
		/// </summary>
		/// <param name="imageID">код изображения документа</param>
		/// <param name="folderID">код рабочей папки</param>
		/// <param name="empID">код сотрудника</param>
		/// <param name="sendType">тип отправки</param>
		/// <param name="pagesType">тип диапазона страниц</param>
		/// <param name="pages">страницы</param>
		/// <param name="formatType">тип конвертации изображения</param>
		/// <param name="colorType">тип цветности</param>
		/// <param name="notes">заметки</param>
		/// <param name="stamps">штампы</param>
		/// <returns></returns>
		public bool DocImageToSendInsertORUpdate(
			int imageID, int folderID, int empID, int sendType, int pagesType, string pages, int formatType, int colorType, int notes, bool stamps, string fileName)
		{
			var query =
				$"IF{Environment.NewLine}" +
					$"NOT EXISTS{Environment.NewLine}" +
					$"(SELECT * FROM {tableName} T{Environment.NewLine}" +
					$"WHERE T.{imageIDField} = @ImageID AND T.{folderIDField} = @FolderID AND T.{empIDField} = @EmpID AND {sendTypeField} = @sendType){Environment.NewLine}{Environment.NewLine}" +

					$"INSERT {tableName} ({folderIDField}, {empIDField}, {sendTypeField}, {imageIDField}, {pagesTypeField}, {pagesField}, {formatTypeField}, " +
					$"{colorTypeField}, {notesField}, {stampsField}, {fileNameField}, {editorField}, {editedField}){Environment.NewLine}" +
					$"SELECT @FolderID, @EmpID, @sendType, @ImageID, @PagesType, @Pages, @FormatType, @ColorType, @Notes, @Stamps, @FileName, 0, GETUTCDATE(){Environment.NewLine}{Environment.NewLine}" +

				$"ELSE{Environment.NewLine}{Environment.NewLine}" +

					$"UPDATE {tableName}{Environment.NewLine}" +
					$"SET {pagesTypeField} = @PagesType, {pagesField} = @Pages, {formatTypeField} = @FormatType, {colorTypeField} = @ColorType, " +
					$"{notesField} = @Notes, {stampsField} = @Stamps, {fileNameField} = @FileName{Environment.NewLine}" +
					$"WHERE {imageIDField} = @ImageID AND {folderIDField} = @FolderID AND {empIDField} = @EmpID AND {sendTypeField} = @sendType";

			void addParams(SqlCommand cmd)
			{
				AddParam(cmd, "@ImageID", SqlDbType.Int, imageID);
				AddParam(cmd, "@FolderID", SqlDbType.Int, folderID);
				AddParam(cmd, "@EmpID", SqlDbType.Int, empID);
				AddParam(cmd, "@sendType", SqlDbType.TinyInt, sendType);
				AddParam(cmd, "@PagesType", SqlDbType.TinyInt, pagesType);
				AddParam(cmd, "@Pages", SqlDbType.VarChar, pages ?? string.Empty);
				AddParam(cmd, "@FormatType", SqlDbType.TinyInt, formatType);
				AddParam(cmd, "@ColorType", SqlDbType.TinyInt, colorType);
				AddParam(cmd, "@Notes", SqlDbType.TinyInt, notes);
				AddParam(cmd, "@Stamps", SqlDbType.Bit, stamps);
				AddParam(cmd, "@FileName", SqlDbType.VarChar, fileName ?? string.Empty);
			}

			using (var conn = new SqlConnection(connectionString))
			{
				return Exec(query, addParams);
			}
		}
		#endregion
	}
}
