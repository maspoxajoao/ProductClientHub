namespace ProductClientHub.Communication.Responses;
public class ReponseErrorMessagesJson
{
    public List<string> Errors { get; private set; }

    public ReponseErrorMessagesJson(string message)
    {
        Errors = [message];
    }

    public ReponseErrorMessagesJson(List<string> messages)
    {
        Errors = messages;
    }
}

