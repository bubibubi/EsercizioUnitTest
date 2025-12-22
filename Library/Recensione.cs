namespace Library;

public class Recensione
{
    public Recensione()
    {
        Valore = 3;
    }

    private int _valore;
    public Film Film { get; set; }
    public Iscritto Iscritto { get; set; }

    public int Valore
    {
        get { return _valore; }
        set
        {
            if (value < 1 || value > 5)
            {
                throw new ArgumentOutOfRangeException("Valore must be between 1 and 5.");
            }

            _valore = value;
        }
    }

    public string Descrizione { get; set; }
}