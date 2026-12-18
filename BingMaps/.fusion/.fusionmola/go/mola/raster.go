package mola

import (
  "encoding/binary"
  "errors"
  "fmt"
  "io"
  "math"
  "os"
)

// Metadata must come from a matching official product label; no projection is inferred.
type Metadata struct {
  Width int `json:"width"`
  Height int `json:"height"`
  ByteOffset int64 `json:"byteOffset"`
  Scale float64 `json:"scale"`
  Offset float64 `json:"offset"`
  Missing *int16 `json:"missing,omitempty"`
  Projection string `json:"projection"`
  ProductID string `json:"productId"`
}
func (m Metadata) Validate() error {
 if m.Width<=0 || m.Height<=0 || m.Width>100000 || m.Height>100000 {return errors.New("invalid raster dimensions")}
 if m.ByteOffset<0 || math.IsNaN(m.Scale) || math.IsInf(m.Scale,0) || m.Scale==0 || math.IsNaN(m.Offset) || math.IsInf(m.Offset,0) {return errors.New("invalid scale, offset or byte offset")}
 if m.Projection!="equirectangular" && m.Projection!="polar-stereographic" {return errors.New("explicit supported projection required")}
 if m.ProductID=="" {return errors.New("product id required")}
 return nil
}
type Reader struct { file *os.File; Meta Metadata }
func Open(path string, m Metadata) (*Reader,error) {
 if err:=m.Validate();err!=nil{return nil,err}
 f,err:=os.Open(path);if err!=nil{return nil,err}
 s,err:=f.Stat();if err!=nil {f.Close();return nil,err}
 required:=m.ByteOffset+int64(m.Width)*int64(m.Height)*2
 if required<0 || s.Size()<required {f.Close();return nil,fmt.Errorf("file too small: need %d bytes",required)}
 return &Reader{f,m},nil
}
func (r *Reader) Close() error {return r.file.Close()}
func (r *Reader) Raw(row,col int)(int16,error){
 if row<0 || col<0 || row>=r.Meta.Height || col>=r.Meta.Width{return 0,errors.New("pixel outside array")}
 pos:=r.Meta.ByteOffset+(int64(row)*int64(r.Meta.Width)+int64(col))*2
 var b [2]byte
 if _,err:=r.file.ReadAt(b[:],pos);err!=nil {if err==io.EOF{return 0,io.ErrUnexpectedEOF};return 0,err}
 return int16(binary.BigEndian.Uint16(b[:])),nil
}
func (r *Reader) Elevation(row,col int)(float64,bool,error){
 v,err:=r.Raw(row,col);if err!=nil{return 0,false,err}
 if r.Meta.Missing!=nil && v==*r.Meta.Missing{return 0,false,nil}
 return float64(v)*r.Meta.Scale+r.Meta.Offset,true,nil
}
