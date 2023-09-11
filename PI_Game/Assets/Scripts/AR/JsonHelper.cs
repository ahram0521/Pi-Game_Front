using UnityEngine;

public static class JsonHelper
{
    public static T[] FromJson<T>(string json)
    {
        // 응답 데이터가 여러 개일 때 
        if (json.Contains("\"data\":["))
        {
            Wrapper<T> dataJson = JsonUtility.FromJson<Wrapper<T>>(json);

            return dataJson.data;
        }
        // 응답 데이터가 단일 일 때 
        else
        {
            SingleWrapper<T> singleDataJson = JsonUtility.FromJson<SingleWrapper<T>>(json);

            T[] data = new T[1];
            data[0] = singleDataJson.data;

            return data;
        }
    }

    [System.Serializable]
    private class Wrapper<T>
    {
        public T[] data;
    }

    private class SingleWrapper<T>
    {
        public T data;
    }
}
