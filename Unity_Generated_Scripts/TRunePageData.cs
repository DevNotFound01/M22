// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace 
{
    public sealed partial class TRunePageData : IMessage<TRunePageData>
    {
        private static readonly MessageParser<TRunePageData> _parser = new MessageParser<TRunePageData>(() => new TRunePageData());
        
        public static MessageParser<TRunePageData> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TRunePageData() { OnConstruction(); }

        partial void OnConstruction();

        private int main_group_;
        public int MainGroup
        {
            get { return main_group_; }
            set { main_group_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> main_vnum_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> MainVnum { get { return main_vnum_; } }

        private int sub_group_;
        public int SubGroup
        {
            get { return sub_group_; }
            set { sub_group_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> sub_vnum_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> SubVnum { get { return sub_vnum_; } }

        public TRunePageData Clone() { return new TRunePageData(this); }

        public TRunePageData(TRunePageData other) : this()
        {
            main_group_ = other.main_group_;
            main_vnum_.Add(other.main_vnum_);
            sub_group_ = other.sub_group_;
            sub_vnum_.Add(other.sub_vnum_);
        }

        public override bool Equals(object other) { return Equals(other as TRunePageData); }
        
        public bool Equals(TRunePageData other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TRunePageData other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
