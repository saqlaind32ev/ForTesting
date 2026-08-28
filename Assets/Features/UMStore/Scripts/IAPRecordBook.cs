using System;
using System.Linq;
using System.Collections.Generic;
using Mindstorm.Variables;
using UnityEngine;

namespace Mindstorm.Store
{
    [CreateAssetMenu(fileName = "IAPRecordBook", menuName = "Store/IAP Record Book")]
    public class IAPRecordBook : ScriptableObject
    {
        [Header("Variables")]
        [SerializeField] private DBString InAppRecordsJson;
        
        [NonSerialized] protected IAPRecordList _iAPRecordList;
        [NonSerialized] private string _lastStringUsed = null;

        #region Public Properties/Methods

        public int LastIAPTime => _iAPRecordList == null ? 0 : _iAPRecordList.LastIAPTime;
        public IAPRecord LastIAPRecordList => GetIAPRecordList().LastOrDefault();
        
        public List<IAPRecord> GetPendingRecords()
        {
            List<IAPRecord> pendingRecords = new List<IAPRecord>();
            for (int i = 0; i < _iAPRecordList.Records.Count; i++)
            {
                var record = _iAPRecordList.Records[i];
                if (record.RecordStatus == IAPRecordStatus.IAPCallbackReceived ||
                    record.RecordStatus == IAPRecordStatus.PendingVerification ||
                    record.RecordStatus == IAPRecordStatus.Valid)
                {
                    Debug.Log($"[INFO][IAP] {record.SkuId} Incomplete purchase record isvalid:{record.IsValid}.");
                    pendingRecords.Add(record);
                }
            }

            for (int i = pendingRecords.Count - 1; i >= 0; i--)
            {
                var record = pendingRecords[i];
                if (!record.IsValid)
                {
                    pendingRecords.Remove(record);
                    _iAPRecordList.Records.Remove(record);
                }
            }

            Save();

            return pendingRecords;
        }
        
        public List<IAPRecord> GetIAPRecordList() 
        {
            if (_iAPRecordList == null ||
                _iAPRecordList.Records == null ||
                _iAPRecordList.Records.Count == 0)
                return new List<IAPRecord>();
    
            return _iAPRecordList.Records;
        }

        public IAPRecord GetIAPRecord(string sku)
        {
            return GetIAPRecordList().FirstOrDefault(x => x.SkuId.Equals(sku));
        }
        
        public void CleanupForRecord(string sku)
        {
            var list = _iAPRecordList.Records.Where(x => x.SkuId.Equals(sku)).ToList();
            if (list.Count > 1)
            {
                var recordToKeep = list[0];
                _iAPRecordList.Records.RemoveAll(x => list.Contains(x));
                _iAPRecordList.Records.Add(recordToKeep);
            }
            
            Save();
        }

        public void AddRecord(IAPRecord record)
        {
            _iAPRecordList.Records.Add(record);
            Save();
        }

        public virtual void UpdateRecordStatus(IAPRecord iAPRecord, IAPRecordStatus iAPRecordStatus)
        {
            iAPRecord.UpdateStatus(iAPRecordStatus);
            Save();
        } 
        
        public void Load()
        {
            if (string.IsNullOrEmpty(_lastStringUsed) ||
                _lastStringUsed != InAppRecordsJson.GetValue() ||
                _iAPRecordList == null ||
                _iAPRecordList.Records == null ||
                _iAPRecordList.Records.Count == 0)
            {
                try
                {

                    _iAPRecordList = JsonUtility.FromJson<IAPRecordList>(InAppRecordsJson.GetValue());
                    _lastStringUsed = InAppRecordsJson.GetValue();
                    if (_iAPRecordList == null)
                    {
                        _iAPRecordList = new IAPRecordList();
                    }
                    else
                    {
                        bool save = false;
                        foreach(var record in _iAPRecordList.Records)
                        {
                            if (record.RecordStatus == IAPRecordStatus.None)
                            {
                                record.RecordStatus = record.StatusEnumFromStr;
                                save = true;
                            }
                        }

                        if (save)
                        {
                            Save();
                        }
                    }
                }
                catch
                {
                    _iAPRecordList = new IAPRecordList();
                }
            }
        }
        
        #endregion

        #region Protected Methods

        protected void Save()
        {
            InAppRecordsJson.SetValue(JsonUtility.ToJson(_iAPRecordList));
            _lastStringUsed = InAppRecordsJson.GetValue();
        }

        #endregion
    }
}