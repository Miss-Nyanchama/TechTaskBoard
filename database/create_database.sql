CREATE DATABASE technical_team_task_board CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE technical_team_task_board;

CREATE USER 'app_user'@'localhost' IDENTIFIED BY 'ChangeMe_123!';
GRANT SELECT, INSERT, UPDATE, DELETE ON technical_team_task_board.* TO 'app_user'@'localhost';

CREATE TABLE users (
  id INT AUTO_INCREMENT PRIMARY KEY,
  username VARCHAR(50) NOT NULL UNIQUE,
  password_hash CHAR(64) NOT NULL,
  full_name VARCHAR(100) NOT NULL,
  role ENUM('Team Lead','Team Member') NOT NULL
);

CREATE TABLE tasks (
  id INT AUTO_INCREMENT PRIMARY KEY,
  title VARCHAR(150) NOT NULL,
  assignee_id INT NOT NULL,
  priority ENUM('Low','Medium','High') NOT NULL DEFAULT 'Medium',
  due_date DATE NOT NULL,
  status ENUM('To Do','In Progress','Done') NOT NULL DEFAULT 'To Do',
  FOREIGN KEY (assignee_id) REFERENCES users(id)
);

CREATE TABLE comments (
  id INT AUTO_INCREMENT PRIMARY KEY,
  task_id INT NOT NULL,
  author_id INT NOT NULL,
  comment_text VARCHAR(500) NOT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (task_id) REFERENCES tasks(id) ON DELETE CASCADE,
  FOREIGN KEY (author_id) REFERENCES users(id)
);

-- Demo accounts only
INSERT INTO users (username, password_hash, full_name, role) VALUES
  ('lead',   SHA2('Lead@123', 256),   'Demo Lead',   'Team Lead'),
  ('member', SHA2('Member@123', 256), 'Demo Member', 'Team Member');