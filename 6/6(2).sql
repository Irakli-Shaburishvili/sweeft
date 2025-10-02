SELECT DISTINCT t.TeacherId, t.FirstName, t.LastName, t.Subject
FROM Teacher t
JOIN TeacherPupil tp ON t.TeacherId = tp.TeacherId
JOIN Pupil p ON p.PupilId = tp.PupilId
WHERE p.FirstName = N'გიორგი';