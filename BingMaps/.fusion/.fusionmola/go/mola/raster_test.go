package mola
import("encoding/binary";"os";"path/filepath";"testing";"math")
func TestOpenAndScale(t *testing.T){
 f:=filepath.Join(t.TempDir(),"test.img"); b:=make([]byte,8)
 for i,v:=range []int16{3,-32768,-2,9}{binary.BigEndian.PutUint16(b[i*2:],uint16(v))}
 if err:=os.WriteFile(f,b,0600);err!=nil{t.Fatal(err)}
 miss:=int16(-32768);m:=Metadata{Width:2,Height:2,Scale:2,Offset:10,Missing:&miss,Projection:"polar-stereographic",ProductID:"TEST"}
 r,err:=Open(f,m);if err!=nil{t.Fatal(err)};defer r.Close()
 v,ok,err:=r.Elevation(0,0);if v!=16||!ok||err!=nil{t.Fatal(v,ok,err)}
 _,ok,err=r.Elevation(0,1);if ok||err!=nil{t.Fatal(ok,err)}
 if _,_,err=r.Elevation(3,1);err==nil{t.Fatal("expected bounds error")}
}
func TestPolarPole(t *testing.T){x,y,e:=PolarStereographic(90,25,0,3396190,true);if e!=nil|| math.Abs(x)>1e-6||math.Abs(y)>1e-6{t.Fatal(x,y,e)}}
func TestMetadataInvalid(t *testing.T){if (Metadata{Width:2,Height:2,Scale:1}).Validate()==nil{t.Fatal("expected projection error")}}
