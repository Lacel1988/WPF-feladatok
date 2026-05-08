-- Adatbázis létrehozása
CREATE DATABASE IF NOT EXISTS mozik
CHARACTER SET utf8
COLLATE utf8_hungarian_ci;

USE mozik;

CREATE TABLE rendezo (
    id INT(11) NOT NULL,
    nev VARCHAR(40) NOT NULL,
    szuletesiEv INT(11) NOT NULL,
    orszag VARCHAR(20) NOT NULL,
    PRIMARY KEY (id)
);

CREATE TABLE film (
    id INT(11) NOT NULL,
    cim VARCHAR(50) NOT NULL,
    mufaj VARCHAR(25) NOT NULL,
    rendezoId INT(11) NOT NULL,
    perc INT(11) NOT NULL,
    PRIMARY KEY (id),
    KEY (rendezoId),
    CONSTRAINT film_ibfk_1 FOREIGN KEY (rendezoId) REFERENCES rendezo(id)
);
