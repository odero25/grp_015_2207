CREATE DATABASE transport_db
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

-- Replace the placeholder password locally before executing this script.
CREATE USER 'transport_app'@'localhost'
  IDENTIFIED BY 'replace_with_a_strong_local_password';

GRANT SELECT, INSERT, UPDATE, DELETE
  ON transport_db.* TO 'transport_app'@'localhost';

FLUSH PRIVILEGES;
