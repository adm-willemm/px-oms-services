CREATE SCHEMA [media]
    AUTHORIZATION [dbo];


GO
DENY ALTER
    ON SCHEMA::[media] TO [SQLDev];


GO
DENY DELETE
    ON SCHEMA::[media] TO [SQLDev];


GO
DENY INSERT
    ON SCHEMA::[media] TO [SQLDev];


GO
DENY UPDATE
    ON SCHEMA::[media] TO [SQLDev];

