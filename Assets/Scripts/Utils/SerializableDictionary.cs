using System;
using System.Collections.Generic;

[Serializable]
public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>
{
    // Simple serializable dictionary wrapper — Unity can serialize when declared in SaveData
}
