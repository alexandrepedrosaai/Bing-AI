package mola
import("encoding/binary";"os";"path/filepath";"strings";"testing")
const valid=`PDS_VERSION_ID = PDS3
TARGET_NAME = "MARS"
INSTRUMENT_ID = "MOLA"
LINES = 2
LINE_SAMPLES = 2
SAMPLE_BITS = 16
SAMPLE_TYPE = MSB_INTEGER
SCALING_FACTOR = 2
OFFSET = -10
END
`
func TestParseAndRead(t *testing.T){m,e:=ParseLabel(strings.NewReader(valid));if e!=nil{t.Fatal(e)};p:=filepath.Join(t.TempDir(),"test.img");f,e:=os.Create(p);if e!=nil{t.Fatal(e)};for _,v:=range []int16{3,7,12,20}{if e=binary.Write(f,binary.BigEndian,v);e!=nil{t.Fatal(e)}};f.Close();r,e:=Open(p,m);if e!=nil{t.Fatal(e)};defer r.Close();v,e:=r.PolarUV(1,0);if e!=nil||v!=4{t.Fatalf("got %v %v",v,e)}}
func TestRejectInvalid(t *testing.T){for _,s:=range []string{strings.Replace(valid,"MARS","VENUS",1),strings.Replace(valid,"MSB_INTEGER","LSB_INTEGER",1),strings.Replace(valid,"LINES = 2","LINES = 0",1)}{if _,e:=ParseLabel(strings.NewReader(s));e==nil{t.Fatal("invalid metadata accepted")}}}
