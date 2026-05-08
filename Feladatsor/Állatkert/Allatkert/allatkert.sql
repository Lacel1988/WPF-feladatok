CREATE DATABASE IF NOT EXISTS allatkert CHARACTER SET utf8 COLLATE utf8_hungarian_ci;
USE allatkert;

DROP TABLE IF EXISTS allatok;
DROP TABLE IF EXISTS gondozok;

CREATE TABLE gondozok (
    id INT(11) NOT NULL,
    nev VARCHAR(50) NOT NULL,
    varos VARCHAR(30) NOT NULL,
    muszak VARCHAR(20) NOT NULL,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_hungarian_ci;

CREATE TABLE allatok (
    id INT(11) NOT NULL,
    nev VARCHAR(50) NOT NULL,
    faj VARCHAR(40) NOT NULL,
    elohely VARCHAR(40) NOT NULL,
    gondozoId INT(11) NOT NULL,
    eletkor INT(11) NOT NULL,
    PRIMARY KEY (id),
    KEY (gondozoId),
    CONSTRAINT allatok_ibfk_1 FOREIGN KEY (gondozoId) REFERENCES gondozok(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_hungarian_ci;

INSERT INTO gondozok (id, nev, varos, muszak) VALUES
(1, 'Nagy Anna', 'Debrecen', 'reggeli'),
(2, 'Kovacs Peter', 'Budapest', 'delutani'),
(3, 'Szabo Lili', 'Szeged', 'ejszakai'),
(4, 'Toth Bence', 'Pecs', 'reggeli'),
(5, 'Varga Nora', 'Miskolc', 'delutani'),
(6, 'Kiss Adam', 'Gyor', 'reggeli'),
(7, 'Molnar Rita', 'Debrecen', 'delutani'),
(8, 'Farkas Mate', 'Budapest', 'ejszakai');

INSERT INTO allatok (id, nev, faj, elohely, gondozoId, eletkor) VALUES
(1, 'Leo', 'oroszlan', 'szavanna', 1, 8),
(2, 'Maya', 'zsiraf', 'szavanna', 1, 12),
(3, 'Zuri', 'zebra', 'szavanna', 1, 6),
(4, 'Kira', 'tigris', 'azsiai erdo', 2, 9),
(5, 'Balu', 'barna medve', 'hegyvideki erdo', 2, 14),
(6, 'Luna', 'farkas', 'fenyves', 2, 5),
(7, 'Koko', 'csimpanz', 'esoerdo', 3, 18),
(8, 'Nala', 'gorilla', 'esoerdo', 3, 21),
(9, 'Rio', 'ara papagaj', 'tropusi haz', 3, 7),
(10, 'Pongo', 'orangutan', 'esoerdo', 3, 16),
(11, 'Dumbo', 'elefant', 'szavanna', 4, 25),
(12, 'Rudi', 'orrszarvu', 'szavanna', 4, 19),
(13, 'Tara', 'vizilo', 'folyopart', 4, 17),
(14, 'Manci', 'pingvin', 'sarkvideki haz', 5, 4),
(15, 'Tappancs', 'vidra', 'folyopart', 5, 3),
(16, 'Samu', 'foka', 'sarkvideki haz', 5, 11),
(17, 'Csiko', 'kenguru', 'ausztral kifuto', 6, 6),
(18, 'Joey', 'koala', 'ausztral kifuto', 6, 8),
(19, 'Tilda', 'emu', 'ausztral kifuto', 6, 5),
(20, 'Bogi', 'lama', 'hegyvideki kifuto', 7, 10),
(21, 'Morzsi', 'alpaka', 'hegyvideki kifuto', 7, 4),
(22, 'Csenge', 'teve', 'sivatagi kifuto', 7, 13),
(23, 'Szikra', 'sivatagi roka', 'sivatagi kifuto', 7, 2),
(24, 'Aqua', 'delfin', 'akvarium', 8, 15),
(25, 'Nemo', 'bohochal', 'akvarium', 8, 1),
(26, 'Pityu', 'teknos', 'hullok haza', 8, 42),
(27, 'Frakk', 'krokodil', 'hullok haza', 8, 31),
(28, 'Sipi', 'kigyó', 'hullok haza', 8, 12),
(29, 'Hera', 'hiuz', 'fenyves', 2, 7),
(30, 'Vili', 'bagoly', 'madarhaz', 5, 9),
(31, 'Ropi', 'szurikata', 'sivatagi kifuto', 7, 3),
(32, 'Mango', 'tukan', 'tropusi haz', 3, 6),
(33, 'Fuge', 'flamingo', 'madarhaz', 5, 5),
(34, 'Panna', 'panda', 'azsiai erdo', 2, 10),
(35, 'Zeusz', 'gepárd', 'szavanna', 1, 7),
(36, 'Maci', 'jegesmedve', 'sarkvideki haz', 5, 20),
(37, 'Tango', 'tapir', 'esoerdo', 3, 12),
(38, 'Bambusz', 'vörös panda', 'azsiai erdo', 2, 4),
(39, 'Csuszka', 'iguana', 'hullok haza', 8, 6),
(40, 'Matyi', 'makákó', 'azsiai erdo', 4, 9),
(41, 'Toni', 'antilop', 'szavanna', 1, 5),
(42, 'Soma', 'vadkutya', 'szavanna', 6, 8),
(43, 'Tigriske', 'leopárd', 'azsiai erdo', 2, 11),
(44, 'Pocak', 'borz', 'fenyves', 6, 4),
(45, 'Mokka', 'mosómedve', 'fenyves', 6, 3);
