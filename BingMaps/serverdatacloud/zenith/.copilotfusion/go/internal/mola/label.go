package mola

import (
  "bufio"
  "fmt"
  "io"
  "strconv"
  "strings"
)

// Label captures the minimum supported PDS3 detached-image metadata.
type Label struct { Lines, Samples, Bits int; SampleType string; Scale, Offset float64; Missing *int16; Target, Instrument string }

func ParseLabel(r io.Reader) (Label,error) {
 l:=Label{Scale:1}; fields:=map[string]string{}; scanner:=bufio.NewScanner(r)
 for scanner.Scan(){ s:=strings.TrimSpace(scanner.Text()); if s=="END" {break}; parts:=strings.SplitN(s,"=",2); if len(parts)!=2 {continue}; key:=strings.TrimSpace(parts[0]); v:=strings.TrimSpace(strings.SplitN(parts[1],"/*",2)[0]); fields[key]=strings.Trim(v," \"'") }
 if err:=scanner.Err();err!=nil{return l,err}
 parseInt:=func(key string)(int,error){x:=strings.Fields(fields[key]);if len(x)==0{return 0,fmt.Errorf("missing %s",key)};return strconv.Atoi(x[0])}
 var err error
 if l.Lines,err=parseInt("LINES");err!=nil{return l,err};if l.Samples,err=parseInt("LINE_SAMPLES");err!=nil{return l,err};if l.Bits,err=parseInt("SAMPLE_BITS");err!=nil{return l,err}
 l.SampleType=fields["SAMPLE_TYPE"];l.Target=fields["TARGET_NAME"];l.Instrument=fields["INSTRUMENT_ID"]
 if l.Lines<1||l.Samples<1||l.Bits!=16{return l,fmt.Errorf("unsupported image dimensions or pixel size")}
 if l.SampleType!="MSB_INTEGER" {return l,fmt.Errorf("supported SAMPLE_TYPE is MSB_INTEGER")}
 if l.Target!="MARS"||l.Instrument!="MOLA"{return l,fmt.Errorf("expected Mars/MOLA metadata")}
 if x:=strings.Fields(fields["SCALING_FACTOR"]);len(x)>0 {l.Scale,err=strconv.ParseFloat(x[0],64);if err!=nil{return l,err}}
 if x:=strings.Fields(fields["OFFSET"]);len(x)>0 {l.Offset,err=strconv.ParseFloat(x[0],64);if err!=nil{return l,err}}
 if x:=strings.Fields(fields["MISSING_CONSTANT"]);len(x)>0 {v,e:=strconv.ParseInt(x[0],10,16);if e!=nil{return l,e}; vv:=int16(v);l.Missing=&vv}
 return l,nil
}
