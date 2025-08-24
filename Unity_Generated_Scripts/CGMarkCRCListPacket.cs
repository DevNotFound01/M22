// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGMarkCRCListPacket : IMessage<CGMarkCRCListPacket>
    {
        private static readonly MessageParser<CGMarkCRCListPacket> _parser = new MessageParser<CGMarkCRCListPacket>(() => new CGMarkCRCListPacket());
        
        public static MessageParser<CGMarkCRCListPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGMarkCRCListPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint image_index_;
        public uint ImageIndex
        {
            get { return image_index_; }
            set { image_index_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> crclist_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Crclist { get { return crclist_; } }

        public CGMarkCRCListPacket Clone() { return new CGMarkCRCListPacket(this); }

        public CGMarkCRCListPacket(CGMarkCRCListPacket other) : this()
        {
            image_index_ = other.image_index_;
            crclist_.Add(other.crclist_);
        }

        public override bool Equals(object other) { return Equals(other as CGMarkCRCListPacket); }
        
        public bool Equals(CGMarkCRCListPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGMarkCRCListPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
