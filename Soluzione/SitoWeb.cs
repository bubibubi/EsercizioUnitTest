using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Soluzione
{
    public class SitoWeb
    {
        public List<Film> Films { get; set; }
        public List<Iscritto> Iscritti { get; set; }

        public List<Recensione> Recensioni { get; set; }


        public float PunteggioMedio(Film film)
        {
            int punteggioTotale = 0;
            int numeroRecensioni = 0;

            foreach (var recensione in Recensioni)
            {
                if (recensione.Film?.Id == film?.Id)
                {
                    punteggioTotale += recensione.Valore;
                    numeroRecensioni++;
                }
            }

            return numeroRecensioni == 0 ? 0 : (float)punteggioTotale / numeroRecensioni;
        }

        public List<Film> FilmPartecipato(Artista artista)
        {
            List<Film> result = new List<Film>();
            foreach (var film in Films)
            {
                foreach (var artistaDelFilm in film.Artisti)
                {
                    if (artistaDelFilm == artista)
                        result.Add(film);
                }
            }
            return result;
        }


        /// <summary>
        /// Restituisce il film migliore.
        /// Nel caso in cui:
        /// * non sia presente alcun film oppure
        /// * nessun film abbia recensioni
        /// viene restituito null
        /// </summary>
        /// <returns>Il miglior film oppure null</returns>
        public Film MigliorFilm()
        {
            Film migliorFilm = null;
            float migliorPunteggio = 0;
            foreach (var film in Films)
            {
                float punteggio = PunteggioMedio(film);
                if (punteggio > migliorPunteggio)
                {
                    migliorPunteggio = punteggio;
                    migliorFilm = film;
                }
            }
            return migliorFilm;
        }

    }
}
