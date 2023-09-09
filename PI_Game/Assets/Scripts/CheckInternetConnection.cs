using UnityEngine;

public class CheckInternetConnection : MonoBehaviour
{
    public bool connectionFail;

    // Start is called before the first frame update
    void Start()
    {
        //SetInternetStatus();
        return;
    }

    // Update is called once per frame
    void Update()
    {
        return;
        //SetInternetStatus();
    }

    void SetInternetStatus()
    {
        connectionFail = Application.internetReachability == NetworkReachability.NotReachable;
    }
}
