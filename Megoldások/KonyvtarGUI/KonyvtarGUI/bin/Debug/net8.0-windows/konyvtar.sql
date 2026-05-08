
CREATE DATABASE IF NOT EXISTS konyvtar CHARACTER SET utf8 COLLATE utf8_hungarian_ci;
USE konyvtar;

CREATE TABLE szerzo (
    id INT PRIMARY KEY,
    nev VARCHAR(50),
    orszag VARCHAR(30)
);

CREATE TABLE konyv (
    id INT PRIMARY KEY,
    cim VARCHAR(100),
    mufaj VARCHAR(50),
    szerzoId INT,
    oldalszam INT,
    FOREIGN KEY (szerzoId) REFERENCES szerzo(id)
);

INSERT INTO szerzo VALUES
(1, 'Jókai Mór', 'magyar'),
(2, 'George Orwell', 'angol'),
(3, 'Isaac Asimov', 'amerikai'),
(4, 'Rejtő Jenő', 'magyar');

INSERT INTO konyv VALUES
(1, 'Az arany ember', 'regeny', 1, 400),
(2, '1984', 'disztopia', 2, 300),
(3, 'Alapitvany', 'sci-fi', 3, 350),
(4, 'Piszkos Fred', 'kaland', 4, 250),
(5, 'Allatfarm', 'szatíra', 2, 200);
