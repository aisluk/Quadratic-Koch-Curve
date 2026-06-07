// BMP paveikslėlio spalvų gylis: 4 bitai - red, green, blue, nenaudojamas
// type 2 quadratic Koch curve

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace Algoritmai_L1
{

    internal class Program
    {       
        static long operations = 0;        

        static void Main(string[] args)
        {
            int width = 4096; // max 20000;
            int height = 4096; // max 20000;
            int maxIterations = 3;

            //Suskaičiuojame bmp paveikslėlio eilutės duomenų kiekį baitais (4 kartotinis) 1000 bit / 32 bit = 31,25 tokiu atveju eilutei reikės 32 baitų po 4 
            int l = ((width * 4 + 31) / 32) * 4;
            //Apibrėžiame taškų masyvą. Masyvo pirmo taško spalvą atitiks masyvo pirmo bito reikšmė
            var t = new byte[height * l];

            // 20000 (20k) x 20k max paveikslėlio dydis. 4 bitų spalvų gylis
            byte[] bytes = new byte[118]
            {
                    //Antraštė
                    0x42, 0x4d,
                    0x0, 0x0, 0x0, 0x0,  //0x3e, 0xf4, 0x1, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,  //0x3e, 0x0, 0x0, 0x0,
                    //Antraštės informacija
                    0x28, 0x0, 0x0, 0x0,
                    0xe8, 0x3, 0x0, 0x0, // plotis
                    0xe8, 0x3, 0x0, 0x0, // aukštis
                    0x1, 0x0,
                    0x4, 0x0,            // spalvų gylis
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0xf4, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x10, 0x0, 0x0, 0x0, // spalvų skaičius
                    0x10, 0x0, 0x0, 0x0, // svarbios spalvos
                    //Spalvų lentelė                     
                    0xff, 0xff, 0xff, 0x0,  // baltas fonas
                    0x0, 0x0, 0x0, 0x0,     // juoda  //256 arba 1
                    0xff, 0xff, 0x0, 0x0,   // 
                    0xff, 0x0, 0x0, 0x0,    // raudona         //6
                    0x0, 0xff, 0x00, 0x0,   // žalia           //4
                    0xff, 0x0, 0xff, 0x0,   // magenta         //5
                    0x0, 0x0, 0xff, 0x0,    // mėlyna
                    0x0, 0xff, 0xff, 0x0,   // žydra           //2
                    0x88, 0x88, 0x88, 0x0,  // pilka
                    0x77, 0x0, 0x0, 0x0,    // tamsiai raudona
                    0x0, 0x77, 0x0, 0x0,    // tamsiai žalia
                    0x0, 0x0, 0x77, 0x0,    // tamsiai melyna  //3
                    0x77, 0x77, 0x0, 0x0,   // olive
                    0x77, 0x0, 0x77, 0x0,   // violetinė
                    0x0, 0x77, 0x77, 0x0,   // teal
                    0x44, 0x44, 0x44, 0x0   // tamsiai pilka
            };

            //Nustatome paveikslėlio plotį į sizeX
            Array.Copy(BitConverter.GetBytes(width), 0, bytes, 0x12, sizeof(int));
            //Nustatone paveikslėlio aukštį į sizeY
            Array.Copy(BitConverter.GetBytes(height), 0, bytes, 0x16, sizeof(int));

            Stopwatch time = new Stopwatch();
            time.Start();
            QuadraticKochCurve(width, height, maxIterations);
            time.Stop();
            TimeSpan timeSpan = time.Elapsed;
            Console.WriteLine($"Laikas: {timeSpan.TotalMilliseconds}");
            Console.WriteLine($"Veiksmai: {operations}");


            void QuadraticKochCurve(int w, int h, int iterations)
            {
                int startX = 0; // pradžios taškai
                int startY = h / 2;
                int endX = w;
                int endY = h / 2;                

                var queue = new Queue<(int x1, int y1, int x2, int y2, int iter)>();
                queue.Enqueue((startX, startY, endX, endY, iterations));

                operations += 6;

                while (queue.Count > 0)
                {
                    var (x1, y1, x2, y2, iter) = queue.Dequeue();
                    if (iter == 0) // jei pasiekta nulinė iteracija
                    {
                        DrawLine(x1, y1, x2, y2, 1); // juoda spalva
                        operations += 2;
                        continue;
                    }
                    int dx = x2 - x1;
                    int dy = y2 - y1;
                    int length = (int)Math.Sqrt(dx * dx + dy * dy);
                    int segmentLength = length / 4;

                    operations += 7;

                    if (x1 == x2) // vertikalus segmentas
                    {
                        int yQ = y1 + (y2 - y1) / 4;
                        int yH = y1 + (y2 - y1) / 2;
                        int y3Q = y1 + 3 * (y2 - y1) / 4;
                        int xLeft = x1 - segmentLength;
                        int xRight = x1 + segmentLength;

                        operations += 6;

                        if (y1 < y2) // piešiama iš apačios į viršų
                        {
                            queue.Enqueue((x1, y1, x1, yQ, iter - 1));
                            queue.Enqueue((x1, yQ, xLeft, yQ, iter - 1));
                            queue.Enqueue((xLeft, yQ, xLeft, yH, iter - 1));
                            queue.Enqueue((xLeft, yH, x1, yH, iter - 1));
                            queue.Enqueue((x1, yH, xRight, yH, iter - 1));
                            queue.Enqueue((xRight, yH, xRight, y3Q, iter - 1));
                            queue.Enqueue((xRight, y3Q, x1, y3Q, iter - 1));
                            queue.Enqueue((x1, y3Q, x1, y2, iter - 1));

                            operations += 8;
                        }
                        else // piešiama iš viršaus į apačią
                        {
                            queue.Enqueue((x1, yQ, x1, y1, iter - 1));
                            queue.Enqueue((x1, yQ, xRight, yQ, iter - 1));
                            queue.Enqueue((xRight, yQ, xRight, yH, iter - 1));
                            queue.Enqueue((xRight, yH, x1, yH, iter - 1));
                            queue.Enqueue((xLeft, y3Q, xLeft, yH, iter - 1));
                            queue.Enqueue((x1, yH, xLeft, yH, iter - 1));
                            queue.Enqueue((x1, y2, x1, y3Q, iter - 1));
                            queue.Enqueue((xLeft, y3Q, x1, y3Q, iter - 1));

                            operations += 8;
                        }
                    }
                    else // horizontalus segmentas
                    {
                        int xQ = x1 + (x2 - x1) / 4;
                        int xH = x1 + (x2 - x1) / 2;
                        int x3Q = x1 + 3 * (x2 - x1) / 4;
                        int yUp = y1 + segmentLength;
                        int yDown = y1 - segmentLength;

                        operations += 6;

                        if (x1 < x2) // piešiama iš kairės į dešinę
                        {
                            queue.Enqueue((x1, y1, xQ, y1, iter - 1));
                            queue.Enqueue((xQ, y1, xQ, yUp, iter - 1));
                            queue.Enqueue((xQ, yUp, xH, yUp, iter - 1));
                            queue.Enqueue((xH, yUp, xH, y1, iter - 1));
                            queue.Enqueue((xH, y1, xH, yDown, iter - 1));
                            queue.Enqueue((xH, yDown, x3Q, yDown, iter - 1));
                            queue.Enqueue((x3Q, yDown, x3Q, y1, iter - 1));
                            queue.Enqueue((x3Q, y1, x2, y1, iter - 1));

                            operations += 8;
                        }
                        else // piešiama iš dešinės į kairę
                        {
                            queue.Enqueue((x2, y1, x3Q, y1, iter - 1));
                            queue.Enqueue((x3Q, y1, x3Q, yUp, iter - 1));
                            queue.Enqueue((x3Q, yUp, xH, yUp, iter - 1));
                            queue.Enqueue((xH, yUp, xH, y1, iter - 1));
                            queue.Enqueue((xH, y1, xH, yDown, iter - 1));
                            queue.Enqueue((xH, yDown, xQ, yDown, iter - 1));
                            queue.Enqueue((xQ, yDown, xQ, y1, iter - 1));
                            queue.Enqueue((xQ, y1, x1, y1, iter - 1));

                            operations += 8;
                        }                       

                        operations += 13;
                    }
                }
            }

            void DrawLine(int x1, int y1, int x2, int y2, int color)
            {
                // Bresenham's line algorithm
                int dx = Math.Abs(x2 - x1);
                int dy = Math.Abs(y2 - y1);
                int sx = x1 < x2 ? 1 : -1;
                int sy = y1 < y2 ? 1 : -1;
                int err = dx - dy;

                operations += 6;

                while (true)
                {
                    SetPixel(x1, y1, color);
                    operations += 2;
                    if (x1 == x2 && y1 == y2)
                    {
                        operations += 1;
                        break;
                    }
                    int e2 = 2 * err;
                    operations += 3;
                    if (e2 > -dy)
                    {
                        err -= dy;
                        x1 += sx;
                        operations += 2;
                    }
                    if (e2 < dx)
                    {
                        err += dx;
                        y1 += sy;
                        operations += 2;
                    }
                }
            }

            void SetPixel(double x, double y, int color)
            {
                int xx = (int)(x + 0.5);
                int yy = (int)(y + 0.5);

                operations += 3;
                if (0 <= xx && xx < width && 0 <= yy && yy < height)
                {
                    operations += 2;
                    t[yy * l + xx / 2] &= (byte)~(0xF0 >> (xx % 2) * 4); // priskiriame 0-inę spalvą arba kitaip nuvalome
                    t[yy * l + xx / 2] |= (byte)(color << ((1 - xx % 2) * 4));  // priskiriame spalvą
                }
            }

            // spausdinamas paveikslėlis
            using (FileStream file = new FileStream("sample.bmp", FileMode.Create, FileAccess.Write))
            {
                file.Write(bytes, 0, bytes.Length);
                file.Write(t, 0, t.Length);
                file.Close();
            }


            /*

            void LineRecursive(int x1, int y1, int x2, int y2, int color) // recursively draw a line
            {
                int x = (x1 + x2) / 2;
                int y = (y1 + y2) / 2;
                if ((x1 - x2) * (x1 - x2) + (y1 - y2) * (y1 - y2) < epsl)
                {
                    SetPixel(x, y, color);
                    return;
                }
                LineRecursive(x1, y1, x, y, color);
                LineRecursive(x, y, x2, y2, color);
            }

            void Line(double start, double end, double otherMiddle, bool vertical, int color)
            {
                if (vertical) // | line up
                {
                    for (int y = (int)start; y < (int)end; y++)
                    {
                        SetPixel(otherMiddle, y, color);
                    }
                }
                else // ---- line sideways (horizontally)
                {
                    for (int x = (int)start; x < (int)end; x++)
                    {
                        SetPixel(x, otherMiddle, color);
                    }

                }
            }

            void DottedLine(int start, int end, int otherMiddle, bool vertical)
            {
                if (vertical) // line up
                {
                    for (int i = start; i < end; i++)
                    {
                        //SetPixel(height/2, width - y - 1, 4);   // | linija up
                        //SetPixel(height - y - 1, width / 2, 4);   // --- linija sideways
                        if (i % 6 == 0) // - - - - linija sideways
                        {
                            SetPixel(otherMiddle, end - i - 1, 4);
                            SetPixel(otherMiddle, end - i,     4);
                            SetPixel(otherMiddle, end - i + 1, 4);
                            SetPixel(otherMiddle, end - i + 2, 4);
                        }
                    }
                }
                else // - - - - line sideways (horizontally)
                {
                    for (int i = start; i < end; i++)
                    {
                        // ai veliau sugalvosiu universal lygti/number
                        //if (y % 8 == 0) // kai 1000x1000 normaliai
                        //if(y % (end/25) == 0)
                        if (i % 6 == 0) //
                        {
                            SetPixel(end - i - 1, otherMiddle, 4);
                            SetPixel(end - i,     otherMiddle, 4);
                            SetPixel(end - i + 1, otherMiddle, 4);
                            SetPixel(end - i + 2, otherMiddle, 4);
                        }
                    }
                    
                }
            }            
                */
        }

        /*
            void DrawLine(int x1, int y1, int x2, int y2, int color)
            {
                // Simple line drawing algorithm
                int xQ = Math.Abs(x2 - x1);
                int yQ = Math.Abs(y2 - y1);
                int sx = x1 < x2 ? 1 : -1;
                int sy = y1 < y2 ? 1 : -1;
                int err = xQ - yQ;

                while (true)
                {
                    SetPixel(x1, y1, color);
                    if (x1 == x2 && y1 == y2) break;
                    int e2 = 2 * err;
                    if (e2 > -yQ)
                    {
                        err -= yQ;
                        x1 += sx;
                    }
                    if (e2 < xQ)
                    {
                        err += xQ;
                        y1 += sy;
                    }
                }
            }


            // per gili rekursija. stack overflow gaunasi
            void RecursiveKochCurve(double xStart, double yStart, double xEnd, double yEnd, int iteration, int maxIteration)
            {
                if (iteration >= maxIteration) // jei pasiekta giliausiai piesiama eilute
                {
                    LineRecursive((int)xStart, (int)yStart, (int)xEnd, (int)yEnd, 1);
                    return;
                }

                double xMiddle = xEnd - xStart;
                double yMiddle = yEnd - yStart;

                // ketvirciu taskai (quarters)
                double x2 = xStart + xMiddle / 4;
                double y2 = yStart + yMiddle / 4;
                double x4 = xStart + 3 * xMiddle / 4;
                double y4 = yStart + 3 * yMiddle / 4;

                // iskilimo taskai
                double x3, y3;
                if (Math.Abs(xMiddle) > Math.Abs(yMiddle))
                {
                    // horizontali
                    x3 = xStart + xMiddle / 2;
                    y3 = yStart + yMiddle / 2 + Math.Abs(xMiddle) / 4 * (yMiddle >= 0 ? 1 : -1);
                }
                else
                {
                    // vertikali
                    x3 = xStart + xMiddle / 2 + Math.Abs(yMiddle) / 4 * (xMiddle >= 0 ? -1 : 1);
                    y3 = yStart + yMiddle / 2;
                }

                // rekursiski kvietimai
                RecursiveKochCurve(xStart, yStart, x2, y2, iteration + 1, maxIteration);
                RecursiveKochCurve(x2, y2, x3, y3, iteration + 1, maxIteration);
                RecursiveKochCurve(x3, y3, x4, y4, iteration + 1, maxIteration);
                RecursiveKochCurve(x4, y4, xEnd, yEnd, iteration + 1, maxIteration);
            }   
        
        }
    */
    }
}
