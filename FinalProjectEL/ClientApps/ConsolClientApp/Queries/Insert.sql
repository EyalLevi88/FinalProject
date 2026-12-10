USE CFDB;
GO

INSERT INTO Areas (AreaName) VALUES 
(N'מרכז'), 
(N'צפון'), 
(N'דרום'), 
(N'ירושלים והסביבה'), 
(N'השרון');

INSERT INTO FitnessLevels (LevelName, LevelRank) VALUES 
(N'מתחיל', 1),
(N'בינוני', 2),
(N'מתקדם', 3);

INSERT INTO TargetUnits (UnitName, RequiredRank) VALUES 
(N'יחידות מיוחדות (מטכ"ל / שייטת 13 / שלדג)', 3),
(N'חטיבת הקומנדו / סיירות חי"ר', 3),
(N'חטיבות החי"ר (גולני / צנחנים / גבעתי / נח"ל)', 2),
(N'שריון / תותחנים / איסוף קרבי', 1);
GO