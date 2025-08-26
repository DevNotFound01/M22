// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TWikiChestDropInfo : IMessage<TWikiChestDropInfo>
    {
        private static readonly MessageParser<TWikiChestDropInfo> _parser = new MessageParser<TWikiChestDropInfo>(() => new TWikiChestDropInfo());
        
        public static MessageParser<TWikiChestDropInfo> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TWikiChestDropInfo() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_start_;
        public uint VnumStart
        {
            get { return vnum_start_; }
            set { vnum_start_ = value; }
        }

        private uint vnum_end_;
        public uint VnumEnd
        {
            get { return vnum_end_; }
            set { vnum_end_ = value; }
        }

        public TWikiChestDropInfo Clone() { return new TWikiChestDropInfo(this); }

        public TWikiChestDropInfo(TWikiChestDropInfo other) : this()
        {
            vnum_start_ = other.vnum_start_;
            vnum_end_ = other.vnum_end_;
        }

        public override bool Equals(object other) { return Equals(other as TWikiChestDropInfo); }
        
        public bool Equals(TWikiChestDropInfo other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TWikiChestDropInfo other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
