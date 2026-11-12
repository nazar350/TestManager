CREATE DATABASE IF NOT EXISTS qa_test_manager
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE qa_test_manager;

CREATE TABLE IF NOT EXISTS Users (
    Id CHAR(36) NOT NULL PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    Role INT NOT NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS Requirements (
    Id CHAR(36) NOT NULL PRIMARY KEY,
    Title VARCHAR(255) NOT NULL,
    Description TEXT
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS TestSuites (
    Id CHAR(36) NOT NULL PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    Description TEXT,
    ParentSuiteId CHAR(36) NULL,
    CONSTRAINT FK_TestSuites_ParentSuite
        FOREIGN KEY (ParentSuiteId) REFERENCES TestSuites(Id)
        ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS TestCases (
    Id CHAR(36) NOT NULL PRIMARY KEY,
    Title VARCHAR(255) NOT NULL,
    Steps TEXT,
    ExpectedResult TEXT,
    SuiteId CHAR(36) NOT NULL,
    CONSTRAINT FK_TestCases_Suite
        FOREIGN KEY (SuiteId) REFERENCES TestSuites(Id)
        ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS TestCaseRequirements (
    TestCaseId CHAR(36) NOT NULL,
    RequirementId CHAR(36) NOT NULL,
    PRIMARY KEY (TestCaseId, RequirementId),
    CONSTRAINT FK_TCR_TestCase
        FOREIGN KEY (TestCaseId) REFERENCES TestCases(Id)
        ON DELETE CASCADE,
    CONSTRAINT FK_TCR_Requirement
        FOREIGN KEY (RequirementId) REFERENCES Requirements(Id)
        ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS TestRuns (
    Id CHAR(36) NOT NULL PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    BuildVersion VARCHAR(50),
    CreatedAt DATETIME NOT NULL,
    AssignedTesterId CHAR(36) NULL,
    CONSTRAINT FK_TestRuns_User
        FOREIGN KEY (AssignedTesterId) REFERENCES Users(Id)
        ON DELETE SET NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS Results (
    Id CHAR(36) NOT NULL PRIMARY KEY,
    Status INT NOT NULL,
    Comment TEXT,
    ExecutedAt DATETIME NOT NULL,
    TestCaseId CHAR(36) NOT NULL,
    TestRunId CHAR(36) NOT NULL,
    CONSTRAINT FK_Results_TestCase
        FOREIGN KEY (TestCaseId) REFERENCES TestCases(Id)
        ON DELETE CASCADE,
    CONSTRAINT FK_Results_TestRun
        FOREIGN KEY (TestRunId) REFERENCES TestRuns(Id)
        ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS Defects (
    Id CHAR(36) NOT NULL PRIMARY KEY,
    Title VARCHAR(255) NOT NULL,
    Description TEXT,
    Severity INT NOT NULL,
    Status INT NOT NULL,
    ResultId CHAR(36) NOT NULL,
    ReportedByUserId CHAR(36) NULL,
    AssignedDeveloperId CHAR(36) NULL,
    CONSTRAINT FK_Defects_Result
        FOREIGN KEY (ResultId) REFERENCES Results(Id)
        ON DELETE CASCADE,
    CONSTRAINT FK_Defects_ReportedBy
        FOREIGN KEY (ReportedByUserId) REFERENCES Users(Id)
        ON DELETE SET NULL,
    CONSTRAINT FK_Defects_AssignedDeveloper
        FOREIGN KEY (AssignedDeveloperId) REFERENCES Users(Id)
        ON DELETE SET NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS Attachments (
    Id CHAR(36) NOT NULL PRIMARY KEY,
    Type INT NOT NULL,
    Data VARCHAR(500) NOT NULL,
    DefectId CHAR(36) NOT NULL,
    CONSTRAINT FK_Attachments_Defect
        FOREIGN KEY (DefectId) REFERENCES Defects(Id)
        ON DELETE CASCADE
) ENGINE=InnoDB;