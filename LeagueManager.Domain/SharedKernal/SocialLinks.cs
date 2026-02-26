namespace LeagueManager.Domain.SharedKernal
{
    public record SocialLinks(
        string FaceboolUrl,
        string XUrl,
        string InstagramUrl,
        string YoutubeUrl
        ) : IValueObject;
   
}
