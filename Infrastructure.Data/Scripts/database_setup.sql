-- MySQL Database Creation Script for Student Grade Management System
-- Run this script to create the database and tables

-- Create Database
CREATE DATABASE IF NOT EXISTS StudentGradeDB;
USE StudentGradeDB;

-- Create Students Table
CREATE TABLE IF NOT EXISTS Students (
    StudentId INT AUTO_INCREMENT PRIMARY KEY,
    StudentName VARCHAR(255) NOT NULL,
    StudentIDNumber VARCHAR(50) NOT NULL UNIQUE,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_student_id_number (StudentIDNumber)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Create StudentCourses Table (for storing grades)
CREATE TABLE IF NOT EXISTS StudentCourses (
    CourseId INT AUTO_INCREMENT PRIMARY KEY,
    StudentId INT NOT NULL,
    CourseName VARCHAR(255) NOT NULL,
    Credits INT NOT NULL CHECK (Credits >= 1 AND Credits <= 4),
    Marks INT NOT NULL CHECK (Marks >= 0 AND Marks <= 100),
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (StudentId) REFERENCES Students(StudentId) ON DELETE CASCADE,
    INDEX idx_student_id (StudentId)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Create Indexes for Performance
CREATE INDEX idx_student_name ON Students(StudentName);
CREATE INDEX idx_course_name ON StudentCourses(CourseName);

-- Sample Data (optional)
INSERT INTO Students (StudentName, StudentIDNumber) VALUES 
('John Doe', 'STU001'),
('Jane Smith', 'STU002'),
('Michael Johnson', 'STU003');

INSERT INTO StudentCourses (StudentId, CourseName, Credits, Marks) VALUES 
(1, 'Mathematics', 4, 85),
(1, 'Physics', 3, 92),
(2, 'Chemistry', 4, 78),
(2, 'Biology', 3, 88),
(3, 'English', 3, 95),
(3, 'History', 2, 80);
