// Genera los efectos de las cinemáticas a partir de ondas y ruido. Son originales: no usan muestras de nadie.
using System;using System.IO;using System.Text;
public static class Sounds{
 const int R=44100;static Random rnd;
 static double[] B(double s){return new double[(int)(s*R)];}
 static double N(){return rnd.NextDouble()*2-1;}
 // Tono con frecuencia variable, ataque y caída
 static void Tone(double[] b,double t,double d,Func<double,double> f,double v,double att=.005,double dec=4,double h2=0,double h3=0){double ph=0;int s=(int)(t*R),n=(int)(d*R);for(int i=0;i<n&&s+i<b.Length;i++){double x=(double)i/n,u=(double)i/R;ph+=2*Math.PI*f(x)/R;double e=Math.Min(1,u/att)*Math.Exp(-dec*x)*Math.Min(1,(1-x)*20);b[s+i]+=v*e*(Math.Sin(ph)+h2*Math.Sin(2*ph)+h3*Math.Sin(3*ph));}}
 // Ruido filtrado por un paso banda de frecuencia variable
 static void Noise(double[] b,double t,double d,Func<double,double> f,double q,double v,Func<double,double> env){double lo=0,ba=0;int s=(int)(t*R),n=(int)(d*R);for(int i=0;i<n&&s+i<b.Length;i++){double x=(double)i/n,g=2*Math.Sin(Math.PI*Math.Min(9000,f(x))/R);lo+=g*ba;double hi=N()-lo-q*ba;ba+=g*hi;b[s+i]+=v*env(x)*ba;}}
 static double Bell(double x){return Math.Sin(Math.PI*x);}
 static double Dec(double x,double k){return Math.Min(1,x*60)*Math.Exp(-k*x)*Math.Min(1,(1-x)*20);}
 static void Save(string dir,string n,double[] b,double peak){double m=0,sum=0;foreach(var v in b)m=Math.Max(m,Math.Abs(v));using(var w=new BinaryWriter(File.Create(Path.Combine(dir,"scene_"+n+".wav")))){w.Write(Encoding.ASCII.GetBytes("RIFF"));w.Write(36+b.Length*2);w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));w.Write(16);w.Write((short)1);w.Write((short)1);w.Write(R);w.Write(R*2);w.Write((short)2);w.Write((short)16);w.Write(Encoding.ASCII.GetBytes("data"));w.Write(b.Length*2);foreach(var v in b){double y=v/m*peak;sum+=y*y;w.Write((short)(y*32767));}}Console.WriteLine("{0,-16}{1:0.00} s  pico {2:0.00}  media {3:0.000}",n,(double)b.Length/R,peak,Math.Sqrt(sum/b.Length));}
 public static void Make(string dir){double[] b;
  rnd=new Random(1);b=B(.28);Noise(b,0,.26,x=>500+2600*x,.5,1,Bell);Tone(b,.12,.14,x=>420+260*x,.5,.004,5);Save(dir,"panel",b,.5);
  b=B(.7);for(int i=0;i<3;i++){double f=380+i*140;Tone(b,i*.2,.16,x=>f+260*x*x,.8,.01,3);}Save(dir,"thought",b,.45);
  b=B(1.5);double[] ar={1046.5,1318.5,1568,2093,2637};for(int i=0;i<5;i++){double f=ar[i];Tone(b,i*.075,1.1,x=>f,.6,.003,6,.25,.12);}Save(dir,"shine",b,.5);
  b=B(.45);Tone(b,0,.42,x=>320+900*Math.Pow(x,.6)+30*Math.Sin(x*50),.8,.006,2.4,.3);Save(dir,"surprise",b,.55);
  rnd=new Random(2);b=B(1.6);double[] sq={0,.14,.42,.55,.68,1.02,1.16,1.36};foreach(double t in sq){double f=2300+900*rnd.NextDouble();Tone(b,t,.1,x=>f+700*Math.Sin(Math.PI*x),.7,.008,2,.15);}Save(dir,"squeaks",b,.45);
  rnd=new Random(3);b=B(1.7);{double ph=0,lp=0;for(int i=0;i<b.Length;i++){double x=(double)i/b.Length;double f=68+70*x+22*Math.Sin(x*17)+10*Math.Sin(x*41);ph+=f/R;double saw=2*(ph-Math.Floor(ph))-1;double grain=.55+.45*Math.Sin(x*300+6*Math.Sin(x*23));double y=saw*grain*Bell(x);lp+=.22*(y-lp);b[i]=lp-.4*Math.Sin(2*Math.PI*ph*5)*Bell(x)*.25;}}Save(dir,"door_creak",b,.5);
  rnd=new Random(4);b=B(1.7);for(int i=0;i<10;i++){double f=(i%2==0?330:392)*(i%4==3?1.12:1);Tone(b,i*.17,.15,x=>f*(1-.12*x),.7,.003,7,.35);Noise(b,i*.17,.04,x=>1500,.7,.25,x=>Dec(x,5));}Save(dir,"tiptoe",b,.45);
  rnd=new Random(5);b=B(1.2);Noise(b,0,1.2,x=>900+350*Math.Sin(x*26),.35,1,x=>Bell(x)*(.45+.55*Math.Abs(Math.Sin(x*13))));Save(dir,"bowl_drag",b,.32);
  rnd=new Random(6);b=B(1.6);Noise(b,0,1.6,x=>x<.5?750:520,.6,1,x=>Math.Exp(-Math.Pow((x-.5)/.17,2)));Tone(b,0,1.6,x=>150-45/(1+Math.Exp(-(x-.5)*18)),.0,.01,0);{double ph=0;for(int i=0;i<b.Length;i++){double x=(double)i/b.Length;ph+=2*Math.PI*(125-38/(1+Math.Exp(-(x-.5)*18)))/R;b[i]+=.35*Math.Exp(-Math.Pow((x-.5)/.19,2))*(Math.Sin(ph)+.5*Math.Sin(2*ph)+.3*Math.Sin(3*ph));}}Save(dir,"car_pass",b,.6);
  b=B(.62);foreach(double t in new[]{0.0,.26})foreach(double f0 in new[]{440.0,554.4}){double f=f0;Tone(b,t,t==0?.16:.32,x=>f,.4,.012,.7,.5,.35);}Save(dir,"car_horn",b,.32);
  rnd=new Random(7);b=B(2.6);Noise(b,0,2.6,x=>4200,1.1,.5,x=>Math.Min(1,Math.Min(x*7,(1-x)*4)));for(int i=0;i<90;i++){double t=rnd.NextDouble()*2.35,f=900+1800*rnd.NextDouble(),v=.05+.16*rnd.NextDouble();Tone(b,t,.035,x=>f*(1+.5*x),v,.002,4);}Save(dir,"rain",b,.4);
  rnd=new Random(8);b=B(1.7);double[] bd={0,.13,.26,.78,.9,1.25,1.36,1.47};int bi=0;foreach(double t in bd){double f=bi++<3?3100:bi<6?2500:3500;Tone(b,t,.1,x=>f+650*Math.Sin(Math.PI*2*x),.6,.01,1.6,.08);}Save(dir,"birds",b,.35);
  rnd=new Random(9);b=B(1.1);Noise(b,0,.95,x=>2600-1900*x,.8,1,x=>Dec(x,4.5));Tone(b,.02,.3,x=>260-150*x,.8,.004,4);for(int i=0;i<9;i++){double f=600+900*rnd.NextDouble();Tone(b,.3+i*.075,.07,x=>f*(1+.7*x),.28,.003,3);}Save(dir,"splash",b,.6);
  rnd=new Random(10);b=B(.5);for(int i=0;i<5;i++){double f=700+800*rnd.NextDouble();Tone(b,i*.075,.09,x=>f*(1+.8*x),.6,.003,3);}Noise(b,0,.2,x=>2400,.8,.3,x=>Dec(x,5));Save(dir,"splash_small",b,.35);
  rnd=new Random(11);b=B(2.8);Noise(b,0,2.8,x=>420+260*Math.Sin(x*7),.28,1,x=>Bell(x)*(.7+.3*Math.Sin(x*11)));Save(dir,"wind",b,.32);
  rnd=new Random(12);b=B(.55);foreach(double t in new[]{0.0,.13,.3})Noise(b,t,.17,x=>5200-1800*x,.7,.8,x=>Dec(x,4)*(.5+.5*rnd.NextDouble()));Save(dir,"paper",b,.4);
  rnd=new Random(13);b=B(5);for(int k=0;k<8;k++)for(int j=0;j<4;j++){double f=k%2==0?4250:3900;Tone(b,k*.6+j*.055+(k%2)*.05,.045,x=>f,k%2==0?.6:.35,.006,1);}Save(dir,"crickets",b,.2);
  rnd=new Random(14);b=B(1.5);for(int k=0;k<4;k++){Noise(b,k*.36,.1,x=>1700,.5,.9,x=>Dec(x,5));Noise(b,k*.36+.12,.08,x=>1100,.5,.6,x=>Dec(x,5));}Save(dir,"munch",b,.4);
  rnd=new Random(15);b=B(2.4);{double p1=0,p2=0;for(int i=0;i<b.Length;i++){double x=(double)i/b.Length;double tr=.6+.4*Math.Sin(2*Math.PI*9*i/R);p1+=2*Math.PI*(98+14*x)/R;p2+=2*Math.PI*(147+22*x)/R;b[i]=Math.Min(1,x*5)*Math.Min(1,(1-x)*6)*tr*(Math.Sin(p1)+.7*Math.Sin(p2)+.35*Math.Sin(3*p1));}}for(int i=0;i<9;i++){double f=950+420*rnd.NextDouble();Tone(b,.15+i*.23,.05,x=>f*(1+.3*x),.75,.003,3);}Save(dir,"eyes",b,.42);
  rnd=new Random(16);b=B(.4);foreach(double t in new[]{0.0,.17}){Noise(b,t,.08,x=>1900,.35,.9,x=>Dec(x,6));Tone(b,t,.16,x=>520,.5,.002,7,.6,.4);}Save(dir,"mail_slot",b,.5);
  rnd=new Random(17);b=B(2.2);{double lp=0;for(int i=0;i<b.Length;i++){double u=(double)i/R,x=u/2.2;double br=Math.Abs(Math.Sin(Math.PI*x*2));double pul=Math.Pow(.5+.5*Math.Sin(2*Math.PI*25*u),3);lp+=.075*(N()-lp);b[i]=br*pul*(lp*2.2+.45*Math.Sin(2*Math.PI*110*u)+.22*Math.Sin(2*Math.PI*220*u))*Math.Min(1,(1-x)*8);}}Save(dir,"purr",b,.5);
 }}
