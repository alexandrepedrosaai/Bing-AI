package mola

import("encoding/binary";"errors";"fmt";"io";"math";"os")

type Raster struct{ File *os.File; Meta Label }
func Open(img string, meta Label)(*Raster,error){ f,e:=os.Open(img);if e!=nil{return nil,e};st,e:=f.Stat();if e!=nil{f.Close();return nil,e};needed:=int64(meta.Lines)*int64(meta.Samples)*2;if needed<=0||st.Size()!=needed {f.Close();return nil,fmt.Errorf("raster bytes %d do not equal metadata requirement %d; do not use detached headers with offsets without explicit conversion",st.Size(),needed)};return &Raster{f,meta},nil }
func (r *Raster) Close()error{return r.File.Close()}
func (r *Raster) At(row,col int)(float64,error){if row<0||col<0||row>=r.Meta.Lines||col>=r.Meta.Samples{return 0,errors.New("pixel outside extent")};buf:=make([]byte,2);_,e:=r.File.ReadAt(buf,int64(row*r.Meta.Samples+col)*2);if e!=nil&&e!=io.EOF{return 0,e};raw:=int16(binary.BigEndian.Uint16(buf));if r.Meta.Missing!=nil&&raw==*r.Meta.Missing{return 0,errors.New("no data")};return float64(raw)*r.Meta.Scale+r.Meta.Offset,nil}
// Polar UV is image-space sampling, avoiding any unverified polar map projection constants.
func(r *Raster) PolarUV(u,v float64)(float64,error){if math.IsNaN(u)||math.IsNaN(v)||u<0||u>1||v<0||v>1{return 0,errors.New("invalid normalized coordinates")};col:=int(math.Round(u*float64(r.Meta.Samples-1)));row:=int(math.Round(v*float64(r.Meta.Lines-1)));return r.At(row,col)}
