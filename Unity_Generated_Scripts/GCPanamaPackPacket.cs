// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPanamaPackPacket : IMessage<GCPanamaPackPacket>
    {
        private static readonly MessageParser<GCPanamaPackPacket> _parser = new MessageParser<GCPanamaPackPacket>(() => new GCPanamaPackPacket());
        
        public static MessageParser<GCPanamaPackPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPanamaPackPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString pack_name_;
        public Google.Protobuf.ByteString PackName
        {
            get { return pack_name_; }
            set { pack_name_ = value; }
        }

        private Google.Protobuf.ByteString abIV_;
        public Google.Protobuf.ByteString Abiv
        {
            get { return abIV_; }
            set { abIV_ = value; }
        }

        public GCPanamaPackPacket Clone() { return new GCPanamaPackPacket(this); }

        public GCPanamaPackPacket(GCPanamaPackPacket other) : this()
        {
            pack_name_ = other.pack_name_;
            abIV_ = other.abIV_;
        }

        public override bool Equals(object other) { return Equals(other as GCPanamaPackPacket); }
        
        public bool Equals(GCPanamaPackPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPanamaPackPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
