using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using Library;

namespace Library.Test
{
    [TestClass]
    public class SitoWebTest
    {
        [TestMethod]
        public void PunteggioMedio_NoRecensioni_ReturnsZero()
        {
            var sito = new SitoWeb
            {
                Films = new List<Film>(),
                Iscritti = new List<Iscritto>(),
                Recensioni = new List<Recensione>()
            };
            var film = new Film { Id = 1, Titolo = "Test" };
            var result = sito.PunteggioMedio(film);
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void PunteggioMedio_RecensioniPresenti_ReturnsAverage()
        {
            var film = new Film { Id = 1, Titolo = "Test" };
            var recensioni = new List<Recensione>
            {
                new Recensione { Film = film, Valore = 4 },
                new Recensione { Film = film, Valore = 2 }
            };
            var sito = new SitoWeb
            {
                Films = new List<Film> { film },
                Iscritti = new List<Iscritto>(),
                Recensioni = recensioni
            };
            var result = sito.PunteggioMedio(film);
            Assert.AreEqual(3, result);
        }

        [TestMethod]
        public void FilmPartecipato_ArtistaHaPartecipato_ReturnsFilms()
        {
            var artista = new Artista { Nome = "Mario", Cognome = "Rossi" };
            var film1 = new Film { Id = 1, Titolo = "Film1", Artisti = new List<Artista> { artista } };
            var film2 = new Film { Id = 2, Titolo = "Film2", Artisti = new List<Artista>() };
            var sito = new SitoWeb
            {
                Films = new List<Film> { film1, film2 },
                Iscritti = new List<Iscritto>(),
                Recensioni = new List<Recensione>()
            };
            var result = sito.FilmPartecipato(artista);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(film1, result[0]);
        }

        [TestMethod]
        public void FilmPartecipato_ArtistaNonHaPartecipato_ReturnsEmpty()
        {
            var artista = new Artista { Nome = "Mario", Cognome = "Rossi" };
            var film = new Film { Id = 1, Titolo = "Film1", Artisti = new List<Artista>() };
            var sito = new SitoWeb
            {
                Films = new List<Film> { film },
                Iscritti = new List<Iscritto>(),
                Recensioni = new List<Recensione>()
            };
            var result = sito.FilmPartecipato(artista);
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void MigliorFilm_NessunFilm_ReturnsNull()
        {
            var sito = new SitoWeb
            {
                Films = new List<Film>(),
                Iscritti = new List<Iscritto>(),
                Recensioni = new List<Recensione>()
            };
            var result = sito.MigliorFilm();
            Assert.IsNull(result);
        }

        [TestMethod]
        public void MigliorFilm_NessunaRecensione_ReturnsNull()
        {
            var film = new Film { Id = 1, Titolo = "Film1", Artisti = new List<Artista>() };
            var sito = new SitoWeb
            {
                Films = new List<Film> { film },
                Iscritti = new List<Iscritto>(),
                Recensioni = new List<Recensione>()
            };
            var result = sito.MigliorFilm();
            Assert.IsNull(result);
        }

        [TestMethod]
        public void MigliorFilm_ConRecensioni_ReturnsBestFilm()
        {
            var film1 = new Film { Id = 1, Titolo = "Film1", Artisti = new List<Artista>() };
            var film2 = new Film { Id = 2, Titolo = "Film2", Artisti = new List<Artista>() };
            var recensioni = new List<Recensione>
            {
                new Recensione { Film = film1, Valore = 3 },
                new Recensione { Film = film2, Valore = 5 }
            };
            var sito = new SitoWeb
            {
                Films = new List<Film> { film1, film2 },
                Iscritti = new List<Iscritto>(),
                Recensioni = recensioni
            };
            var result = sito.MigliorFilm();
            Assert.AreEqual(film2, result);
        }
    }
}