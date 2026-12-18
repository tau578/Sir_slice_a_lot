// Cuts the margin of 120 pixels off the raw background from KeyArt.cs and blends the edges, so that the picture can be tiled: Tile.Make(raw, 120).
using System; using System.Drawing; using System.Drawing.Imaging; using System.Runtime.InteropServices;
public static class Tile {
  static byte[] Get(Bitmap b){ var d=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format24bppRgb); var a=new byte[d.Stride*b.Height]; Marshal.Copy(d.Scan0,a,0,a.Length); b.UnlockBits(d); return a; }
  public static Bitmap Make(string raw,int m){ using(var r=new Bitmap(raw)) using(var b=r.Clone(new Rectangle(0,0,r.Width,r.Height),PixelFormat.Format24bppRgb)){ int w=b.Width-2*m,h=b.Height-2*m,s=(b.Width*3+3)/4*4; var a=Get(b);
    var o=new Bitmap(w,h,PixelFormat.Format24bppRgb); var d=o.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format24bppRgb); var q=new byte[d.Stride*h];
    Func<int,double> k=i=>{ double t=Math.Min(1.0,i/(double)m); return t*t*(3-2*t); };
    for(int y=0;y<h;y++)for(int x=0;x<w;x++)for(int c=0;c<3;c++){ double u=k(x),v=k(y); Func<int,int,double> P=(X,Y)=>a[Y*s+X*3+c];
      double top=P(x+m,y+m); if(u<1) top=u*top+(1-u)*P(x+m+w,y+m); if(v<1){ double low=P(x+m,y+m+h); if(u<1) low=u*low+(1-u)*P(x+m+w,y+m+h); top=v*top+(1-v)*low; }
      q[y*d.Stride+x*3+c]=(byte)Math.Round(top); }
    Marshal.Copy(q,0,d.Scan0,q.Length); o.UnlockBits(d); return o; } }
}
