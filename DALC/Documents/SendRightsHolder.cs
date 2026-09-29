using System;
using System.Collections.Generic;
using System.Linq;

namespace Kesco.Lib.Win.Data.DALC.Documents
{
	[Flags]
	public enum SendRight
	{
		CanNone = 0,
		CanEmail = 1,
		CanDownload = 2,
		CanPrint = 4,
		CanAll = CanEmail | CanDownload | CanPrint,
	}

	public class SendRightsHolder
	{
		private readonly DocumentDALC documentDALC;
		private Dictionary<int, SendRight> dbDocsSendRightsAll = new Dictionary<int, SendRight>();
		private Dictionary<int, SendRight> dbDocsSendRightsCurrent = new Dictionary<int, SendRight>();
		private SendRight filesSendRight = SendRight.CanNone;
		private SendRight minDBDocsSendRight = SendRight.CanAll;//для пустой коллекции всегда CanAll
		private SendRight maxDBDocsSendRight = SendRight.CanNone;
		private readonly bool expandDictionary = true;
		private readonly object locker = new object();

		public SendRight FilesSendRight => filesSendRight;
		public SendRight MinDBDocsSendRight => minDBDocsSendRight;//для пустой коллекции всегда CanAll
		public SendRight MaxDBDocsSendRight => maxDBDocsSendRight;

		public EventHandler HasBeenUpdated;

		public SendRightsHolder(DocumentDALC documentDALC, bool expand = true)
		{
			this.documentDALC = documentDALC;
			this.expandDictionary = expand;

			ResetFilesSendRights(false);
		}

		public Dictionary<int, SendRight> GetDBDocsSendRights()
		{
			Dictionary<int, SendRight> res;

			lock (locker)
			{
				res = new Dictionary<int, SendRight>(dbDocsSendRightsCurrent);
			}

			return res;
		}

		/// <summary>
		/// очищает словари
		/// </summary>
		public void Clear(bool isDiskImages, bool resetUnsaved)
		{
			lock (locker)
			{
				dbDocsSendRightsAll.Clear();
				dbDocsSendRightsCurrent.Clear();
				minDBDocsSendRight = SendRight.CanAll;
				maxDBDocsSendRight = SendRight.CanNone;
			}

			if (resetUnsaved)
			{
				ResetFilesSendRights(isDiskImages);
			}
			else
			{
				filesSendRight = SendRight.CanNone;
			}

			HasBeenUpdated?.Invoke(this, EventArgs.Empty);
		}

		/// <summary>
		/// определяет права для несохранённых документов
		/// </summary>
		public void ResetFilesSendRights(bool isDiskImages)
		{
			if (!(documentDALC is null))
			{
				filesSendRight = isDiskImages? SendRight.CanAll : documentDALC.GetSendRightForUnsavedDocument();
				HasBeenUpdated?.Invoke(this, EventArgs.Empty);
			}
		}

		/// <summary>
		/// пересоздаёт словари прав на основании перечисления кодов документов
		/// </summary>
		/// <param name="docIDs">коды документов</param>
		public void ResetDBDocsSendRights(IEnumerable<int> docIDs)
		{
			if (!(documentDALC is null))
			{
				lock (locker)
				{
					dbDocsSendRightsAll = documentDALC.GetSendRightsForDBDocuments(docIDs, out maxDBDocsSendRight, out minDBDocsSendRight);
					dbDocsSendRightsCurrent = new Dictionary<int, SendRight>(dbDocsSendRightsAll);
				}

				HasBeenUpdated?.Invoke(this, EventArgs.Empty);
			}
		}

		/// <summary>
		/// пересоздаёт словари прав на основании на основании единственного документа
		/// </summary>
		/// <param name="docID">коды документов</param>
		public void ResetDBDocSendRight(int docID)
		{
			if (!(documentDALC is null))
			{
				lock (locker)
				{
					var sendRight = documentDALC.GetSendRightForDBDocument(docID);
					dbDocsSendRightsAll = new Dictionary<int, SendRight>() { [docID] = sendRight };
					dbDocsSendRightsCurrent = new Dictionary<int, SendRight>(dbDocsSendRightsAll);
					minDBDocsSendRight = sendRight;
					maxDBDocsSendRight = sendRight;
				}

				HasBeenUpdated?.Invoke(this, EventArgs.Empty);
			}
		}

		public SendRight GetSendRightForDocument(int docID)
		{
			lock (locker)
			{
				SendRight res;

				if (!dbDocsSendRightsCurrent.ContainsKey(docID))
				{
					if (dbDocsSendRightsAll.ContainsKey(docID))
					{
						res = dbDocsSendRightsAll[docID];
						dbDocsSendRightsCurrent[docID] = res;
						return res;
					}
					else
					{
						res = documentDALC.GetSendRightForDBDocument(docID);
						dbDocsSendRightsCurrent[docID] = res;

						if (expandDictionary)
						{
							dbDocsSendRightsAll[docID] = res;
						}

						return res;
					}
				}
				else
				{
					res = dbDocsSendRightsCurrent[docID];

					if (expandDictionary && !dbDocsSendRightsAll.ContainsKey(docID))
					{
						dbDocsSendRightsAll[docID] = res;
					}

					return res;
				}
			}
		}

		/// <summary>
		/// добавляет новые доки в словарь и пересчитывает права
		/// словарь current всегда соответсвует переданному перечислению
		/// словарь all расширяется если параметр expand = true
		/// </summary>
		/// <param name="docIDs">новые документы</param>
		public void SoftUpdateDBDocsSendRights(IEnumerable<int> docIDs)
		{
			if (documentDALC is not null)
			{
				docIDs ??= [];

				lock (locker)
				{
					var oldDocIDs = dbDocsSendRightsCurrent.Keys.Except(docIDs).ToList();//были в старом словаре, но не были во входящих данных

					foreach (var doc in oldDocIDs)
					{
						dbDocsSendRightsCurrent.Remove(doc);//убираем лишние
					}

					maxDBDocsSendRight = SendRight.CanNone;
					minDBDocsSendRight = SendRight.CanAll;

					var intersectIDs = dbDocsSendRightsCurrent.Keys.Intersect(docIDs).ToList();//были и там и там

					foreach (var doc in intersectIDs)
					{
						maxDBDocsSendRight |= dbDocsSendRightsCurrent[doc];
						minDBDocsSendRight &= dbDocsSendRightsCurrent[doc];
					}

					var newDocIDs = docIDs.Except(dbDocsSendRightsCurrent.Keys).ToList();//были во входящих данных, но не были в старом словаре

					IEnumerable<int> reallyNewDocIDs;
					IEnumerable<int> notReallyNewDocIDs = null;

					if (expandDictionary)
					{
						reallyNewDocIDs = newDocIDs.Except(dbDocsSendRightsAll.Keys).ToList();//не было в большом общем словаре
						notReallyNewDocIDs = newDocIDs.Intersect(dbDocsSendRightsAll.Keys).ToList();//были в большом общем словаре
					}
					else
					{
						reallyNewDocIDs = newDocIDs;
					}

					var reallyNewRights = documentDALC.GetSendRightsForDBDocuments(
						reallyNewDocIDs, out SendRight newMaxSendRight, out SendRight newMinSendRight);

					foreach (var kvp in reallyNewRights)
					{
						dbDocsSendRightsCurrent.Add(kvp.Key, kvp.Value);//добавляем новые в текущий словарь

						if (expandDictionary)
						{
							dbDocsSendRightsAll.Add(kvp.Key, kvp.Value);//добавляем новые в большой словарь
						}
					}

					maxDBDocsSendRight |= newMaxSendRight;
					minDBDocsSendRight &= newMinSendRight;

					if (!(notReallyNewDocIDs is null))
					{
						foreach (var doc in notReallyNewDocIDs)
						{
							var sendRight = dbDocsSendRightsAll[doc];
							dbDocsSendRightsCurrent[doc] = sendRight;

							maxDBDocsSendRight |= sendRight;
							minDBDocsSendRight &= sendRight;
						}
					}
				}

				HasBeenUpdated?.Invoke(this, EventArgs.Empty);
			}
		}
	}
}