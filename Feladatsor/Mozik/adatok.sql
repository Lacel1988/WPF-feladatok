USE mozik;

INSERT INTO rendezo (id, nev, szuletesiEv, orszag) VALUES
(1, 'Christopher Nolan', 1970, 'angol'),
(2, 'Quentin Tarantino', 1963, 'amerikai'),
(3, 'Francis Ford Coppola', 1939, 'amerikai'),
(4, 'Olivier Nakache', 1973, 'francia'),
(5, 'Bong Joon-ho', 1969, 'del-koreai'),
(6, 'Pedro Almodovar', 1949, 'spanyol'),
(7, 'Ridley Scott', 1937, 'angol'),
(8, 'Denis Villeneuve', 1967, 'kanadai');

INSERT INTO film (id, cim, mufaj, rendezoId, perc) VALUES
(1, 'Eredet', 'sci-fi', 1, 148),
(2, 'Ponyvaregeny', 'krimi', 2, 154),
(3, 'A keresztapa', 'krimi', 3, 175),
(4, 'Eletrevalok', 'vigjatek', 4, 112),
(5, 'Eloskodok', 'thriller', 5, 132),
(6, 'Volver', 'drama', 6, 121),
(7, 'Gladiator', 'tortenelmi', 7, 155),
(8, 'Dune', 'sci-fi', 8, 155),
(9, 'Sotet lovag', 'akcio', 1, 152),
(10, 'Kill Bill', 'akcio', 2, 111),
(11, 'Szarnyas fejvadasz', 'sci-fi', 7, 117),
(12, 'Arrival', 'sci-fi', 8, 116);
