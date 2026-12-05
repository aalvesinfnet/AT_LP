INSERT INTO Destinos (Nome, Pais)
VALUES ('Paraty', 'Brasil'), ('Pernambuco', 'Brasil'), ('Rio de Janeiro', 'Brasil');

INSERT INTO DestinoPacoteTuristico (DestinosId, PacotesId)
SELECT Id, 1 FROM Destinos WHERE Nome IN ('Paraty', 'Rio de Janeiro')
UNION ALL
SELECT Id, 2 FROM Destinos WHERE Nome IN ('Pernambuco', 'Rio de Janeiro');