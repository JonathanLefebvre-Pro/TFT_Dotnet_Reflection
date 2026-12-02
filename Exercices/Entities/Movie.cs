namespace Exercices.Entities;

public class Movie
{
    public int Id { get; set; }
    public string Titre { get; set; } = "";
    public int Annee { get; set; }
    public double Note { get; set; }

    public int? NullableTest { get; set; }
    private string _commentaireInterne = "à revoir";

    public string Resume() => $"{Titre} ({Annee}) - {Note}/10";
    public void AjusterNote(double delta) => Note = Math.Clamp(Note + delta, 0, 10);
}
