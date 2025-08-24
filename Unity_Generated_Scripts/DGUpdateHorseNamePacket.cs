// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGUpdateHorseNamePacket : IMessage<DGUpdateHorseNamePacket>
    {
        private static readonly MessageParser<DGUpdateHorseNamePacket> _parser = new MessageParser<DGUpdateHorseNamePacket>(() => new DGUpdateHorseNamePacket());
        
        public static MessageParser<DGUpdateHorseNamePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGUpdateHorseNamePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint player_id_;
        public uint PlayerId
        {
            get { return player_id_; }
            set { player_id_ = value; }
        }

        private Google.Protobuf.ByteString horse_name_;
        public Google.Protobuf.ByteString HorseName
        {
            get { return horse_name_; }
            set { horse_name_ = value; }
        }

        public DGUpdateHorseNamePacket Clone() { return new DGUpdateHorseNamePacket(this); }

        public DGUpdateHorseNamePacket(DGUpdateHorseNamePacket other) : this()
        {
            player_id_ = other.player_id_;
            horse_name_ = other.horse_name_;
        }

        public override bool Equals(object other) { return Equals(other as DGUpdateHorseNamePacket); }
        
        public bool Equals(DGUpdateHorseNamePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGUpdateHorseNamePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
