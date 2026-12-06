CREATE DATABASE CallCenterATS;
GO
USE CallCenterATS;
GO
CREATE TABLE dbo.Users(
 UserID INT IDENTITY(1,1) PRIMARY KEY, Username NVARCHAR(50) NOT NULL UNIQUE,
 PasswordHash CHAR(64) NOT NULL, FullName NVARCHAR(150) NOT NULL,
 Role NVARCHAR(30) NOT NULL CHECK(Role IN ('Admin','Recruitment Manager','Interviewer')),
 IsActive BIT NOT NULL DEFAULT 1, CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
);
CREATE TABLE dbo.CallCenterAccounts(
 AccountID INT IDENTITY(1,1) PRIMARY KEY, AccountName NVARCHAR(120) NOT NULL,
 Classification NVARCHAR(20) NOT NULL CHECK(Classification IN ('Voice','Non-Voice')),
 LineOfBusiness NVARCHAR(200) NOT NULL, IsActive BIT NOT NULL DEFAULT 1
);
CREATE TABLE dbo.Applicants(
 ApplicantID INT IDENTITY(1,1) PRIMARY KEY, ApplicantNumber NVARCHAR(30) NOT NULL UNIQUE,
 FirstName NVARCHAR(80) NOT NULL, MiddleInitial NVARCHAR(10) NULL, LastName NVARCHAR(80) NOT NULL,
 Email NVARCHAR(150) NOT NULL, ContactNumber NVARCHAR(30) NOT NULL,
 AccountID INT NOT NULL REFERENCES dbo.CallCenterAccounts(AccountID),
 AssignedInterviewerID INT NOT NULL REFERENCES dbo.Users(UserID),
 ResumePath NVARCHAR(500) NULL, CurrentStage NVARCHAR(80) NOT NULL DEFAULT 'Initial Screening',
 OverallStatus NVARCHAR(20) NOT NULL DEFAULT 'Pending'
 CHECK(OverallStatus IN ('Pending','Passed','Failed','Hired')),
 DateApplied DATETIME NOT NULL DEFAULT GETDATE()
);
CREATE TABLE dbo.PipelineEvaluations(
 EvalID INT IDENTITY(1,1) PRIMARY KEY, ApplicantID INT NOT NULL REFERENCES dbo.Applicants(ApplicantID),
 StageNumber INT NOT NULL CHECK(StageNumber BETWEEN 1 AND 5),
 StageName NVARCHAR(80) NOT NULL, Status NVARCHAR(20) NOT NULL DEFAULT 'Pending'
 CHECK(Status IN ('Pending','Passed','Failed','Hired')),
 Remarks NVARCHAR(1000) NULL, EvaluatedBy INT NULL REFERENCES dbo.Users(UserID),
 EvaluatedDate DATETIME NULL, CONSTRAINT UQ_Pipeline_Applicant_Stage UNIQUE(ApplicantID,StageNumber)
);
INSERT dbo.Users(Username,PasswordHash,FullName,Role) VALUES
('admin',CONVERT(VARCHAR(64),HASHBYTES('SHA2_256','Admin@123'),2),'System Administrator','Admin'),
('manager',CONVERT(VARCHAR(64),HASHBYTES('SHA2_256','Manager@123'),2),'Recruitment Manager','Recruitment Manager'),
('interviewer1',CONVERT(VARCHAR(64),HASHBYTES('SHA2_256','Interview@123'),2),'Interviewer One','Interviewer'),
('interviewer2',CONVERT(VARCHAR(64),HASHBYTES('SHA2_256','Interview@123'),2),'Interviewer Two','Interviewer');
INSERT dbo.CallCenterAccounts(AccountName,Classification,LineOfBusiness) VALUES
('Customer Care','Voice','Inbound Customer Support'),
('Digital Support','Non-Voice','Email and Chat Support');
GO
