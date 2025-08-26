// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGUpdateRightsPacket : IMessage<GGUpdateRightsPacket>
    {
        private static readonly MessageParser<GGUpdateRightsPacket> _parser = new MessageParser<GGUpdateRightsPacket>(() => new GGUpdateRightsPacket());
        
        public static MessageParser<GGUpdateRightsPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGUpdateRightsPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint gm_level_;
        public uint GmLevel
        {
            get { return gm_level_; }
            set { gm_level_ = value; }
        }

        public GGUpdateRightsPacket Clone() { return new GGUpdateRightsPacket(this); }

        public GGUpdateRightsPacket(GGUpdateRightsPacket other) : this()
        {
            name_ = other.name_;
            gm_level_ = other.gm_level_;
        }

        public override bool Equals(object other) { return Equals(other as GGUpdateRightsPacket); }
        
        public bool Equals(GGUpdateRightsPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGUpdateRightsPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
