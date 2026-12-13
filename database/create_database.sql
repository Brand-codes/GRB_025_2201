
CREATE DATABASE IF NOT EXISTS cohort_management_db;

USE cohort_management_db;

-- 1. Users
CREATE TABLE users (
    user_id INT AUTO_INCREMENT PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    role ENUM('Programme Coordinator', 'Facilitator') NOT NULL
);

-- 2. Cohorts
CREATE TABLE cohorts (
    cohort_id INT AUTO_INCREMENT PRIMARY KEY,
    cohort_name VARCHAR(100) NOT NULL,
    start_date DATE NOT NULL,
    end_date DATE NOT NULL,
    description TEXT
);

-- 3. Students
CREATE TABLE students (
    student_id INT AUTO_INCREMENT PRIMARY KEY,
    cohort_id INT NOT NULL,
    full_name VARCHAR(100) NOT NULL,
    university VARCHAR(150) NOT NULL,
    course VARCHAR(100) NOT NULL,
    FOREIGN KEY (cohort_id) REFERENCES cohorts(cohort_id)
);

-- 4. Activities
CREATE TABLE activities (
    activity_id INT AUTO_INCREMENT PRIMARY KEY,
    cohort_id INT NOT NULL,
    facilitator_id INT NOT NULL,
    activity_name VARCHAR(150) NOT NULL,
    activity_date DATE NOT NULL,
    start_time TIME NOT NULL,
    end_time TIME NOT NULL,
    venue VARCHAR(150) NOT NULL,
    FOREIGN KEY (cohort_id) REFERENCES cohorts(cohort_id),
    FOREIGN KEY (facilitator_id) REFERENCES users(user_id)
);

-- 5. Attendance
CREATE TABLE attendance (
    attendance_id INT AUTO_INCREMENT PRIMARY KEY,
    student_id INT NOT NULL,
    activity_id INT NOT NULL,
    attendance_status ENUM('Present', 'Absent', 'Late') NOT NULL,
    marked_by INT NOT NULL,
    date_marked TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (student_id, activity_id),
    FOREIGN KEY (student_id) REFERENCES students(student_id),
    FOREIGN KEY (activity_id) REFERENCES activities(activity_id),
    FOREIGN KEY (marked_by) REFERENCES users(user_id)
);
