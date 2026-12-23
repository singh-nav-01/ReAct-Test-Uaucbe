

  UPDATE dbo.CredentialSource
  SET UserName = 'petronas\sdpi.read',Password='__REPLACE_ME__',ConnectionString = 'LDAP://KLCC.PETRONET.DIR/DC=KLCC,DC=PETRONET,DC=DIR'
  WHERE DomainName = 'KLCC'

