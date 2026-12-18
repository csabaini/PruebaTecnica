namespace HelpDesk.Domain.Comun;

public static class RestriccionesCampos
{
    public const int TitleMinLength = 5;
    public const int TitleMaxLength = 120;
    public const int DescriptionMinLength = 10;
    public const int DescriptionMaxLength = 2000;
    public const int CommentTextMinLength = 2;
    public const int CommentTextMaxLength = 1000;
    public const int EmailMinLength = 6;
    public const int EmailMaxLength = 150;
    public const int DisplayNameMinLength = 2;
    public const int DisplayNameMaxLength = 100;
}
