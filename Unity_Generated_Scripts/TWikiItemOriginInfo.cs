// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TWikiItemOriginInfo : IMessage<TWikiItemOriginInfo>
    {
        private static readonly MessageParser<TWikiItemOriginInfo> _parser = new MessageParser<TWikiItemOriginInfo>(() => new TWikiItemOriginInfo());
        
        public static MessageParser<TWikiItemOriginInfo> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TWikiItemOriginInfo() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private bool is_mob_;
        public bool IsMob
        {
            get { return is_mob_; }
            set { is_mob_ = value; }
        }

        public TWikiItemOriginInfo Clone() { return new TWikiItemOriginInfo(this); }

        public TWikiItemOriginInfo(TWikiItemOriginInfo other) : this()
        {
            vnum_ = other.vnum_;
            is_mob_ = other.is_mob_;
        }

        public override bool Equals(object other) { return Equals(other as TWikiItemOriginInfo); }
        
        public bool Equals(TWikiItemOriginInfo other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TWikiItemOriginInfo other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
