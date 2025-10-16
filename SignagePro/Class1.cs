using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ClassLibrary1
{
    public class SignageGenerator
    {
        #region Data Tables (Sin cambios)
        private static readonly Dictionary<int, Dictionary<int, double>> SpaceTable = new Dictionary<int, Dictionary<int, double>>
        {
            { 1, new Dictionary<int, double> { { 200, 48 }, { 300, 71 }, { 400, 96 } } },
            { 2, new Dictionary<int, double> { { 200, 38 }, { 300, 57 }, { 400, 76 } } },
            { 3, new Dictionary<int, double> { { 200, 25 }, { 300, 38 }, { 400, 50 } } },
            { 4, new Dictionary<int, double> { { 200, 13 }, { 300, 19 }, { 400, 26 } } }
        };

        private static readonly Dictionary<char, Dictionary<int, double>> LetterWidthTable = new Dictionary<char, Dictionary<int, double>>
        {
            {'A', new Dictionary<int, double> { { 200, 170 }, { 300, 255 }, { 400, 340 } } },
            {'B', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'C', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'D', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'E', new Dictionary<int, double> { { 200, 124 }, { 300, 186 }, { 400, 248 } } },
            {'F', new Dictionary<int, double> { { 200, 124 }, { 300, 186 }, { 400, 248 } } },
            {'G', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'H', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'I', new Dictionary<int, double> { { 200, 32 }, { 300, 48 }, { 400, 64 } } },
            {'J', new Dictionary<int, double> { { 200, 127 }, { 300, 190 }, { 400, 254 } } },
            {'K', new Dictionary<int, double> { { 200, 140 }, { 300, 210 }, { 400, 280 } } },
            {'L', new Dictionary<int, double> { { 200, 124 }, { 300, 186 }, { 400, 248 } } },
            {'M', new Dictionary<int, double> { { 200, 157 }, { 300, 236 }, { 400, 314 } } },
            {'N', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'O', new Dictionary<int, double> { { 200, 143 }, { 300, 214 }, { 400, 286 } } },
            {'P', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'Q', new Dictionary<int, double> { { 200, 143 }, { 300, 214 }, { 400, 286 } } },
            {'R', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'S', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'T', new Dictionary<int, double> { { 200, 124 }, { 300, 186 }, { 400, 248 } } },
            {'U', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'V', new Dictionary<int, double> { { 200, 152 }, { 300, 229 }, { 400, 304 } } },
            {'W', new Dictionary<int, double> { { 200, 178 }, { 300, 267 }, { 400, 356 } } },
            {'X', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'Y', new Dictionary<int, double> { { 200, 171 }, { 300, 257 }, { 400, 342 } } },
            {'Z', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } }
        };

        private static readonly Dictionary<char, Dictionary<int, double>> NumeralWidthTable = new Dictionary<char, Dictionary<int, double>>
        {
            {'1', new Dictionary<int, double> { { 200, 50 }, { 300, 74 }, { 400, 98 } } },
            {'2', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'3', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'4', new Dictionary<int, double> { { 200, 149 }, { 300, 224 }, { 400, 298 } } },
            {'5', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'6', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'7', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'8', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'9', new Dictionary<int, double> { { 200, 137 }, { 300, 205 }, { 400, 274 } } },
            {'0', new Dictionary<int, double> { { 200, 143 }, { 300, 214 }, { 400, 286 } } }
        };
        #endregion

        #region Helper Methods (Sin cambios)
        private int GetCodeNumber(char preceding, char following)
        {
            if (char.IsLetter(preceding) != char.IsLetter(following) || char.IsWhiteSpace(preceding) || char.IsWhiteSpace(following)) return 1;
            if (char.IsLetter(preceding) && char.IsLetter(following))
            {
                string followingGroup1 = "BDEFHIKLMNPRU", followingGroup2 = "CGOSXZ", followingGroup3 = "AJTVWY";
                switch (preceding)
                {
                    case 'A': if (followingGroup3.Contains(following)) return 4; return 2;
                    case 'B': if (followingGroup1.Contains(following)) return 1; return 2;
                    case 'C': if (followingGroup3.Contains(following)) return 3; return 2;
                    case 'D': if (followingGroup1.Contains(following)) return 1; return 2;
                    case 'E': if (followingGroup3.Contains(following)) return 3; return 2;
                    case 'F': if (followingGroup3.Contains(following)) return 3; return 2;
                    case 'G': if (followingGroup1.Contains(following)) return 1; return 2;
                    case 'H': if (followingGroup1.Contains(following)) return 1; if (followingGroup2.Contains(following)) return 1; return 2;
                    case 'I': if (followingGroup1.Contains(following)) return 1; if (followingGroup2.Contains(following)) return 1; return 2;
                    case 'J': if (followingGroup1.Contains(following)) return 1; if (followingGroup2.Contains(following)) return 1; return 2;
                    case 'K': if (followingGroup3.Contains(following)) return 3; return 2;
                    case 'L': if (followingGroup3.Contains(following)) return 4; if (followingGroup2.Contains(following)) return 1; return 2;
                    case 'M': if (followingGroup1.Contains(following)) return 1; if (followingGroup2.Contains(following)) return 1; return 2;
                    case 'N': if (followingGroup1.Contains(following)) return 1; if (followingGroup2.Contains(following)) return 1; return 2;
                    case 'O': if (followingGroup1.Contains(following)) return 1; return 2;
                    case 'P': if (followingGroup1.Contains(following)) return 1; return 2;
                    case 'Q': if (followingGroup1.Contains(following)) return 1; return 2;
                    case 'R': if (followingGroup1.Contains(following)) return 1; return 2;
                    case 'S': if (followingGroup1.Contains(following)) return 1; return 2;
                    case 'T': if (followingGroup3.Contains(following)) return 4; return 2;
                    case 'U': if (followingGroup1.Contains(following)) return 1; if (followingGroup2.Contains(following)) return 1; return 2;
                    case 'V': if (followingGroup3.Contains(following)) return 4; return 2;
                    case 'W': if (followingGroup3.Contains(following)) return 4; return 2;
                    case 'X': if (followingGroup3.Contains(following)) return 3; return 2;
                    case 'Y': if (followingGroup3.Contains(following)) return 4; return 2;
                    case 'Z': if (followingGroup3.Contains(following)) return 3; return 2;
                }
            }
            if (char.IsDigit(preceding) && char.IsDigit(following))
            {
                string followingGroup1 = "15", followingGroup3 = "47";
                if (preceding == '1') { if (followingGroup3.Contains(following)) return 2; return 1; }
                if ("236890".Contains(preceding)) { if (followingGroup1.Contains(following)) return 1; return 2; }
                if ("47".Contains(preceding)) { if (followingGroup1.Contains(following)) return 2; return 4; }
                if (preceding == '5') { if (followingGroup1.Contains(following)) return 1; return 2; }
            }
            return 1;
        }

        private bool TryGetCharacterWidth(char character, int heightKey, out double width)
        {
            character = char.ToUpper(character); Dictionary<int, double> widthDict = null;
            if (char.IsLetter(character) && LetterWidthTable.ContainsKey(character)) widthDict = LetterWidthTable[character];
            else if (char.IsDigit(character) && NumeralWidthTable.ContainsKey(character)) widthDict = NumeralWidthTable[character];
            if (widthDict != null && widthDict.ContainsKey(heightKey)) { width = widthDict[heightKey]; return true; }
            width = 0; return false;
        }

        private double GetSpace(int codeNumber, int heightKey)
        {
            if (SpaceTable.ContainsKey(codeNumber) && SpaceTable[codeNumber].ContainsKey(heightKey)) return SpaceTable[codeNumber][heightKey];
            return 0;
        }
        #endregion

        [CommandMethod("CREAR_SENAL")]
        public void CreateSignage()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            PromptStringOptions pso = new PromptStringOptions("\nIntroduzca el texto a generar: ");
            pso.AllowSpaces = true;
            PromptResult pr = ed.GetString(pso);
            if (pr.Status != PromptStatus.OK) return;
            string inputText = pr.StringResult.ToUpper().Trim();

            if (string.IsNullOrEmpty(inputText)) return;

            PromptKeywordOptions pkoHeight = new PromptKeywordOptions("\nSeleccione la altura de los caracteres [100mm/200mm/400mm/1m/2m/4m]: ");
            pkoHeight.Keywords.Add("100mm"); pkoHeight.Keywords.Add("200mm"); pkoHeight.Keywords.Add("400mm");
            pkoHeight.Keywords.Add("1m"); pkoHeight.Keywords.Add("2m"); pkoHeight.Keywords.Add("4m");
            pkoHeight.Keywords.Default = "4m";
            PromptResult pkrHeight = ed.GetKeywords(pkoHeight);
            if (pkrHeight.Status != PromptStatus.OK) return;
            string selectedHeight = pkrHeight.StringResult;

            double Hps = 0, Hes = 0;
            switch (selectedHeight)
            {
                case "100mm": Hps = Hes = 100; break;
                case "200mm": Hps = Hes = 200; break;
                case "400mm": Hps = Hes = 400; break;
                case "1m": Hps = 1000; Hes = 1000 / 2.5; break;
                case "2m": Hps = 2000; Hes = 2000 / 2.5; break;
                case "4m": Hps = 4000; Hes = 4000 / 2.5; break;
            }

            const int baseHeightForTables = 400;
            PromptPointOptions ppo = new PromptPointOptions("\nSeleccione el punto de inserción inicial: ");
            PromptPointResult ppr = ed.GetPoint(ppo);
            if (ppr.Status != PromptStatus.OK) return;

            Point3d initialPosition = ppr.Value;
            Point3d currentPosition = initialPosition;

            // Lista para guardar las entidades creadas y poder ponerlas por delante del sombreado
            List<ObjectId> createdEntities = new List<ObjectId>();

            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = trans.GetObject(db.BlockTableId, OpenMode.ForRead) as BlockTable;
                BlockTableRecord ms = trans.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                for (int i = 0; i < inputText.Length; i++)
                {
                    char currentChar = inputText[i];

                    if (char.IsWhiteSpace(currentChar))
                    {
                        double spaceAdvanceInMillimeters = 0;
                        switch (selectedHeight)
                        {
                            case "100mm": spaceAdvanceInMillimeters = 100; break;
                            case "200mm": spaceAdvanceInMillimeters = 150; break;
                            case "400mm": spaceAdvanceInMillimeters = 200; break;
                            default:
                                const double baseSpaceForLargeSigns = 200.0;
                                spaceAdvanceInMillimeters = (Hes / baseHeightForTables) * baseSpaceForLargeSigns;
                                break;
                        }
                        double advanceInMeters = spaceAdvanceInMillimeters / 1000.0;
                        currentPosition = new Point3d(currentPosition.X + advanceInMeters, currentPosition.Y, currentPosition.Z);
                        continue;
                    }

                    string blockName = "";
                    double scaleX = 1.0, scaleY = 1.0;
                    switch (selectedHeight)
                    {
                        case "1m": blockName = $"{currentChar} (1 m)"; break;
                        case "2m": blockName = $"{currentChar} (2 m)"; break;
                        case "4m": blockName = $"{currentChar} (4 m)"; break;
                        case "100mm": blockName = $"{currentChar} (1 m)"; scaleY = 0.1; scaleX = 0.25; break;
                        case "200mm": blockName = $"{currentChar} (2 m)"; scaleY = 0.1; scaleX = 0.25; break;
                        case "400mm": blockName = $"{currentChar} (4 m)"; scaleY = 0.1; scaleX = 0.25; break;
                    }

                    if (bt.Has(blockName))
                    {
                        BlockReference br = new BlockReference(currentPosition, bt[blockName]);
                        br.ScaleFactors = new Scale3d(scaleX, scaleY, 1.0);
                        ms.AppendEntity(br);
                        trans.AddNewlyCreatedDBObject(br, true);
                        createdEntities.Add(br.ObjectId);
                    }
                    else
                    {
                        ed.WriteMessage($"\nAdvertencia: Bloque '{blockName}' no encontrado. Se usará texto simple como sustituto.");
                        DBText textFallback = new DBText { Position = currentPosition, TextString = currentChar.ToString(), Height = Hps / 1000.0, HorizontalMode = TextHorizontalMode.TextLeft, VerticalMode = TextVerticalMode.TextBase, AlignmentPoint = currentPosition };
                        ms.AppendEntity(textFallback);
                        trans.AddNewlyCreatedDBObject(textFallback, true);
                        createdEntities.Add(textFallback.ObjectId);
                    }

                    if (i < inputText.Length - 1)
                    {
                        TryGetCharacterWidth(currentChar, baseHeightForTables, out double charWidthBase);
                        double charWidthScaled = (Hes / baseHeightForTables) * charWidthBase;
                        double spaceValueInMillimeters = 0;
                        char nextChar = inputText[i + 1];

                        if (!char.IsWhiteSpace(nextChar))
                        {
                            int codeNumber = GetCodeNumber(currentChar, nextChar);
                            double spaceBase = GetSpace(codeNumber, baseHeightForTables);
                            spaceValueInMillimeters = (Hes / baseHeightForTables) * spaceBase;
                        }

                        double advanceInMeters = (charWidthScaled + spaceValueInMillimeters) / 1000.0;
                        currentPosition = new Point3d(currentPosition.X + advanceInMeters, currentPosition.Y, currentPosition.Z);
                    }
                }

                // ==================== CÁLCULO DE RECTÁNGULO CORREGIDO ====================

                // 1. Calcular el ancho del último carácter.
                char lastChar = inputText[inputText.Length - 1];
                TryGetCharacterWidth(lastChar, baseHeightForTables, out double lastCharWidthBase);
                double lastCharWidthScaledInMeters = (Hes / baseHeightForTables * lastCharWidthBase) / 1000.0;

                // 2. El ancho total es la distancia hasta el INICIO del último carácter, más su propio ancho.
                double totalWidthInMeters = (currentPosition.X - initialPosition.X) + lastCharWidthScaledInMeters;
                double totalHeightInMeters = Hps / 1000.0;

                Point3d p1 = initialPosition;
                Point3d p3 = new Point3d(initialPosition.X + totalWidthInMeters, initialPosition.Y + totalHeightInMeters, initialPosition.Z);

                PromptDoubleOptions pdo1 = new PromptDoubleOptions("\nIntroduzca la distancia para el fondo amarillo (en metros): ");
                pdo1.DefaultValue = 0.5;
                PromptDoubleResult pdr1 = ed.GetDouble(pdo1);
                if (pdr1.Status != PromptStatus.OK) { trans.Commit(); return; }
                double offset1 = pdr1.Value;

                Point3d p1_off1 = new Point3d(p1.X - offset1, p1.Y - offset1, p1.Z);
                Point3d p3_off1 = new Point3d(p3.X + offset1, p3.Y + offset1, p3.Z);
                Polyline yellowBox = new Polyline(4);
                yellowBox.AddVertexAt(0, new Point2d(p1_off1.X, p1_off1.Y), 0, 0, 0);
                yellowBox.AddVertexAt(1, new Point2d(p3_off1.X, p1_off1.Y), 0, 0, 0);
                yellowBox.AddVertexAt(2, new Point2d(p3_off1.X, p3_off1.Y), 0, 0, 0);
                yellowBox.AddVertexAt(3, new Point2d(p1_off1.X, p3_off1.Y), 0, 0, 0);
                yellowBox.Closed = true;
                ms.AppendEntity(yellowBox);
                trans.AddNewlyCreatedDBObject(yellowBox, true);

                Hatch yellowHatch = new Hatch();
                yellowHatch.SetHatchPattern(HatchPatternType.PreDefined, "SOLID");
                yellowHatch.ColorIndex = 2;
                ms.AppendEntity(yellowHatch);
                trans.AddNewlyCreatedDBObject(yellowHatch, true);
                yellowHatch.Associative = true;
                yellowHatch.AppendLoop(HatchLoopTypes.Outermost, new ObjectIdCollection { yellowBox.ObjectId });
                yellowHatch.EvaluateHatch(true);

                PromptDoubleOptions pdo2 = new PromptDoubleOptions("\nIntroduzca la distancia para el marco negro (en metros): ");
                pdo2.DefaultValue = 0.2;
                PromptDoubleResult pdr2 = ed.GetDouble(pdo2);
                if (pdr2.Status != PromptStatus.OK) { trans.Commit(); return; }
                double offset2 = pdr2.Value;

                Point3d p1_off2 = new Point3d(p1_off1.X - offset2, p1_off1.Y - offset2, p1_off1.Z);
                Point3d p3_off2 = new Point3d(p3_off1.X + offset2, p3_off1.Y + offset2, p3_off1.Z);
                Polyline blackBox = new Polyline(4);
                blackBox.AddVertexAt(0, new Point2d(p1_off2.X, p1_off2.Y), 0, 0, 0);
                blackBox.AddVertexAt(1, new Point2d(p3_off2.X, p1_off2.Y), 0, 0, 0);
                blackBox.AddVertexAt(2, new Point2d(p3_off2.X, p3_off2.Y), 0, 0, 0);
                blackBox.AddVertexAt(3, new Point2d(p1_off2.X, p3_off2.Y), 0, 0, 0);
                blackBox.Closed = true;
                ms.AppendEntity(blackBox);
                trans.AddNewlyCreatedDBObject(blackBox, true);

                Hatch blackHatch = new Hatch();
                blackHatch.SetHatchPattern(HatchPatternType.PreDefined, "SOLID");
                blackHatch.ColorIndex = 7;
                ms.AppendEntity(blackHatch);
                trans.AddNewlyCreatedDBObject(blackHatch, true);
                blackHatch.Associative = true;
                blackHatch.AppendLoop(HatchLoopTypes.Outermost, new ObjectIdCollection { blackBox.ObjectId });
                blackHatch.AppendLoop(HatchLoopTypes.Default, new ObjectIdCollection { yellowBox.ObjectId });
                blackHatch.EvaluateHatch(true);

                DrawOrderTable dot = trans.GetObject(ms.DrawOrderTableId, OpenMode.ForWrite) as DrawOrderTable;
                // Enviar sombreados al fondo Y traer las letras al frente
                dot.MoveToBottom(new ObjectIdCollection { yellowHatch.ObjectId, blackHatch.ObjectId });
                dot.MoveToTop(new ObjectIdCollection(createdEntities.ToArray()));

                trans.Commit();
                ed.WriteMessage("\nGeneración de señal y marco finalizada.");
            }
        }
    }
}