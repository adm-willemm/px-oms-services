CREATE SCHEMA [wrkflw]
    AUTHORIZATION [dbo];


GO
DENY ALTER
    ON SCHEMA::[wrkflw] TO [SQLDev];


GO
DENY DELETE
    ON SCHEMA::[wrkflw] TO [SQLDev];


GO
DENY INSERT
    ON SCHEMA::[wrkflw] TO [SQLDev];


GO
DENY UPDATE
    ON SCHEMA::[wrkflw] TO [SQLDev];

