namespace WhatsappCloudApi.Notifications;

public abstract class Notification
{
    public NotificationType Type { get; }
    protected Notification(NotificationType type)
    {
        Type = type;
    }
}
public abstract class Notification<TEntry> : Notification
    where TEntry : Value, new()
{
    [JsonPropertyName("entry")]
    public List<Entry<TEntry>> Entry { get; init; } = [];
    
    protected Notification(NotificationType type) : base(type)
    {
    }
}

public enum NotificationType
{
    ReceivedMessage,
}

public class Metadata
{
    [JsonPropertyName("display_phone_number")]
    public string DisplayPhoneNumber {get; set; } = null!;
    
    [JsonPropertyName("phone_number_id")]
    public string PhoneNumberId {get; set; } = null!;
    
}
public abstract class Value
{
    [JsonPropertyName("metadata")] 
    public Metadata MetaData { get; init; } = new();
}
public class Change<TValue> 
    where TValue : Value, new()
{
    [JsonPropertyName("value")]
    public TValue Value { get; init; } = new();
}


public abstract class Entry
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;
    
}
public class Entry<TValue>  : Entry
    where TValue : Value, new()
{
    [JsonPropertyName("changes")]
    public List<Change<TValue>> Changes { get; init; } = [];
}


public class Profile
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;
}

public class Contact
{
    [JsonPropertyName("profile")]
    public Profile Profile {get; init; } = new();
    
    [JsonPropertyName("wa_id")]
    public string WhatsappId {get; init; } = null!;
    
}

public abstract class ReceivedMessage
{
    [JsonPropertyName("from")]
    public string From {get; init; } = null!;
    
    [JsonPropertyName("id")]
    public string Id { get; init; } = null!;
        
    [JsonPropertyName("timestamp")]
    public string Timestamp {get; init; } = null!;
    
    [JsonPropertyName("type")]
    public ReceivedMessageType Type {get; }
    
    protected ReceivedMessage(ReceivedMessageType type)
    {
        Type = type;
    }
}

public enum ReceivedMessageType
{
    Text,
}

public class ReceivedTextMessage() : ReceivedMessage(ReceivedMessageType.Text)
{
    [JsonPropertyName("text")]
    public TextObject Text { get; init; } = new();
}

public class ReceivedMessageEntry<TReceivedMessage> : Value
    where TReceivedMessage : ReceivedMessage
{
    [JsonPropertyName("contacts")]
    public List<Contact> Contacts { get; init; } = [];
    
    [JsonPropertyName("messages")]
    public List<TReceivedMessage> Messages { get; init; } = [];
}

public class MessageNotification<TReceivedMessage>() 
    : Notification<ReceivedMessageEntry<TReceivedMessage>>(NotificationType.ReceivedMessage)
    where TReceivedMessage : ReceivedMessage;