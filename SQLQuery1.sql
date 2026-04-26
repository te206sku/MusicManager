INSERT INTO MusicGroup ([Name], [CreationYear], [Country], [HitParadePlace])
VALUES
(N'Imagine Dragons', 2008, N'США', 1),
(N'Queen', 1970, N'Великобритания', 2),
(N'Кино', 1981, N'СССР', 3);
GO


INSERT INTO Performer ([Lastname], [Firstname], [Age], [Role], [MusicGroupId])
VALUES
(N'Рейнольдс', N'Дэн', 36, N'Вокалист', 1),
(N'Меркьюри', N'Фредди', 45, N'Вокалист', 2),
(N'Цой', N'Виктор', 28, N'Вокалист', 3),
(N'Мэй', N'Брайан', 40, N'Гитарист', 2);
GO


INSERT INTO Song ([Title], [Composer], [TextAuthor], [CreationDate], [MusicGroupId])
VALUES
(N'Believer', N'Imagine Dragons', N'Imagine Dragons', '2017-02-01', 1),
(N'Radioactive', N'Imagine Dragons', N'Imagine Dragons', '2012-10-29', 1),
(N'Bohemian Rhapsody', N'Freddie Mercury', N'Freddie Mercury', '1975-10-31', 2),
(N'We Will Rock You', N'Brian May', N'Brian May', '1977-10-07', 2),
(N'Группа крови', N'Виктор Цой', N'Виктор Цой', '1988-01-01', 3);
GO